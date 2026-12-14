using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Services;

public class OrderService(AppDbContext db, IConfiguration cfg, PrintService printer)
{
    public async Task<Order> CreateAsync(
        CreateOrderRequest req, Guid staffId, CancellationToken ct)
    {
        if (req.Items.Count == 0)
            throw new InvalidOperationException("Order has no items.");

        var tz = TimeZoneInfo.FindSystemTimeZoneById(cfg["TimeZone"] ?? "UTC");
        var today = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz));

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // Serialize short-code allocation across concurrent clients
        await db.Database.ExecuteSqlRawAsync(
            "EXEC sp_getapplock @Resource='order_code', @LockMode='Exclusive', " +
            "@LockOwner='Transaction', @LockTimeout=5000;", ct);

        var counter = await db.DailyCounters.FindAsync([today], ct);
        if (counter is null)
        {
            counter = new DailyCounter { Day = today, LastValue = 1 };
            db.DailyCounters.Add(counter);
        }
        else counter.LastValue++;

        await db.SaveChangesAsync(ct);

        var shift = await db.Shifts
            .Where(s => s.ClosedAt == null)
            .OrderByDescending(s => s.OpenedAt)
            .FirstOrDefaultAsync(ct);

        var order = new Order
        {
            ShortCode = $"A{counter.LastValue:D3}",
            BusinessDay = today,
            ShiftId = shift?.Id,
            CreatedBy = staffId,
            Notes = req.Notes,
            PaymentMethod = req.PaymentMethod // <-- ADD THIS

        };

        int idx = 0;
        foreach (var it in req.Items)
        {
            // Debug: Print to terminal to verify extras are arriving
            Console.WriteLine($"DEBUG: Received {it.Modifiers?.Count ?? 0} modifiers for {it.Name}");

            var modifierCost = it.Modifiers?.Sum(m => m.Price) ?? 0;

            order.Items.Add(new OrderItem
            {
                MenuItemId = it.MenuItemId,
                NameSnapshot = it.Name,
                UnitPrice = it.UnitPrice + modifierCost,
                Qty = it.Qty,
                Notes = it.Notes,
                SelectedModifiers = it.Modifiers ?? new(), // <-- THIS SAVES THEM TO THE DB
                SortOrder = idx++,
            });
        }

        db.Orders.Add(order);

        // Compute totals (also stored for fast reads)
        order.Subtotal = order.Items.Sum(i => i.UnitPrice * i.Qty);
        order.Total = order.Subtotal;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        // Try to print; failure doesn't roll back the order
        try
        {
            await printer.TryPrintAsync(order, ct);
            order.PrintedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            // Logged by PrintService; order stays created
            _ = ex;
        }

        return order;
    }
}