using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Takeaway.Api.Data;
using Takeaway.Api.Dtos;
using Takeaway.Api.Services;
using Takeaway.Api.Entities;
using Order = Takeaway.Api.Entities.Order;


namespace Takeaway.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController(AppDbContext db, OrderService orders, PrintService printer) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? status,
        [FromQuery] string? search, 
        [FromQuery] DateTimeOffset? updatedSince,
        [FromQuery] int take = 100)
    {
        var q = db.Orders.AsNoTracking().Include(o => o.Items).AsQueryable();
        if (!string.IsNullOrEmpty(status))
        {
            var statuses = status.Split(',');
            q = q.Where(o => statuses.Contains(o.Status));
        }
        if (updatedSince.HasValue)
            q = q.Where(o => o.CreatedAt > updatedSince.Value ||
                             o.ReadyAt > updatedSince.Value ||
                             o.CollectedAt > updatedSince.Value);

        var list = await q.OrderByDescending(o => o.CreatedAt)
                          .Take(take)
                          .Select(o => ToDto(o))
                          .ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var o = await db.Orders.AsNoTracking().Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        return o is null ? NotFound() : Ok(ToDto(o));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest req)
    {
        var staffId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = await orders.CreateAsync(req, staffId, HttpContext.RequestAborted);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, ToDto(order));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusRequest req)
    {
        var o = await db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (o is null) return NotFound();

        var now = DateTimeOffset.UtcNow;
        switch (req.Status)
        {
            case "ready": o.Status = "ready"; o.ReadyAt = now; break;
            case "collected": o.Status = "collected"; o.CollectedAt = now; break;
            case "cancelled": o.Status = "cancelled"; o.CancelledAt = now; break;
            default: return BadRequest(new { message = "Unknown status." });
        }
        await db.SaveChangesAsync();
        return Ok(ToDto(o));
    }

    [HttpPost("{id:guid}/reprint")]
    public async Task<IActionResult> Reprint(Guid id)
    {
        var o = await db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (o is null) return NotFound();
        await printer.TryPrintAsync(o);
        return NoContent();
    }

    private static OrderDto ToDto(Entities.Order o) => new(
         o.Id, o.ShortCode, o.Status, o.Subtotal, o.Total, o.Notes,
         o.CreatedAt, o.PrintedAt, o.ReadyAt, o.CollectedAt, o.CancelledAt, o.PaymentMethod,
         o.Items.OrderBy(i => i.SortOrder)
             .Select(i => new OrderItemDto(
                 i.Id,
                 i.NameSnapshot,
                 i.UnitPrice,
                 i.Qty,
                 i.LineTotal,
                 i.Notes,
                 i.SelectedModifiers,
                 i.SendToKitchen // <-- ADDED HERE
             ))
             .ToList());
}