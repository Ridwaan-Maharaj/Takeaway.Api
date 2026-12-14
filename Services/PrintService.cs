using System.IO.Ports;
using Takeaway.Api.Entities;

namespace Takeaway.Api.Services;

public class PrintService(IConfiguration cfg, ILogger<PrintService> log)
{
    private readonly bool _enabled = cfg.GetValue<bool>("Printer:Enabled");
    private readonly string _portName = cfg["Printer:PortName"] ?? "COM5";
    private readonly int _baud = cfg.GetValue("Printer:BaudRate", 9600);
    private readonly int _paperWidth = cfg.GetValue("Printer:PaperWidth", 58);
    private readonly string _qrBase = cfg["Printer:QrPayloadBaseUrl"] ?? "";

    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task TryPrintAsync(Order order, CancellationToken ct = default)
    {
        if (!_enabled) return;

        await _lock.WaitAsync(ct);
        try
        {
            // 1. Print Customer Copy FIRST (So they can pay)
            var customerCopy = BuildReceipt(order, isChefCopy: false);
            await Task.Run(() => WriteToPort(customerCopy), ct);

            await Task.Delay(500, ct);

            // 2. Check if ANY item requires the kitchen. If yes, print Chef Copy.
            bool needsChef = order.Items.Any(i => i.SendToKitchen);
            if (needsChef)
            {
                var chefCopy = BuildReceipt(order, isChefCopy: true);
                await Task.Run(() => WriteToPort(chefCopy), ct);
            }

            log.LogInformation("Printed copies for order {Code}", order.ShortCode);
        }
        finally { _lock.Release(); }
    }


    private void WriteToPort(byte[] bytes)
    {
        using var port = new SerialPort(_portName, _baud, Parity.None, 8, StopBits.One)
        {
            WriteTimeout = 5000,
            Handshake = Handshake.None,
        };
        port.Open();
        // Chunk to 128 bytes — cheap BT printers have small buffers
        for (int i = 0; i < bytes.Length; i += 128)
        {
            int len = Math.Min(128, bytes.Length - i);
            port.Write(bytes, i, len);
            port.BaseStream.Flush();
            Thread.Sleep(15);
        }
        port.Close();
    }

    private byte[] BuildReceipt(Order order, bool isChefCopy)
    {
        var b = new EscPosBuilder(_paperWidth);
        var tz = TimeZoneInfo.FindSystemTimeZoneById(cfg["TimeZone"] ?? "UTC");
        var local = TimeZoneInfo.ConvertTime(order.CreatedAt, tz);

        // Header
        b.AlignCenter()
         .Size(0, 1).Bold() // <-- Changed to 0,1 (Normal width, double height)
         .Line(isChefCopy ? "*** CHEF COPY ***" : "*** CUSTOMER COPY ***")
         .Bold(false).Size(0, 0)
         .Line(local.ToString("HH:mm"))
         .Feed();

        // Order Number (Big)
        b.AlignCenter().Size(2, 2).Bold().Line(order.ShortCode).Bold(false).Size(0, 0);

        // Only print the QR code on the Customer's copy
        if (!isChefCopy)
        {
            b.AlignCenter().QrCode(order.ShortCode, 6).Feed();
        }

        b.AlignLeft().Rule();

        // --- UPDATE THIS LOOP ---
        // If it's a chef copy, ONLY loop through items where SendToKitchen is true
        var itemsToPrint = isChefCopy
            ? order.Items.Where(i => i.SendToKitchen)
            : order.Items;

        foreach (var it in itemsToPrint.OrderBy(x => x.SortOrder))
        {
            if (isChefCopy)
            {
                // Chef copy: Big text, no prices
                b.Size(1, 1).Line($"{it.Qty} x {it.NameSnapshot}").Size(0, 0);

                if (it.SelectedModifiers != null)
                {
                    foreach (var mod in it.SelectedModifiers)
                    {
                        b.Line($"   + {mod.Name} x{it.Qty}"); // Tells chef exactly how many extras
                    }
                }
                if (!string.IsNullOrEmpty(it.Notes))
                    b.Line($"   -> {it.Notes}");
            }
            else
            {
                // Customer copy: Show base price, then extras
                var modCost = it.SelectedModifiers?.Sum(m => m.Price) ?? 0;
                var basePrice = it.UnitPrice - modCost;

                b.TwoColumn($"{it.Qty} x {it.NameSnapshot}", (basePrice * it.Qty).ToString("0.00"));

                if (it.SelectedModifiers != null)
                {
                    foreach (var mod in it.SelectedModifiers)
                    {
                        // Multiply the extra price by qty so the math adds up to the total
                        var priceText = mod.Price > 0 ? $"+{(mod.Price * it.Qty):0.00}" : "";
                        b.Line($"   + {mod.Name} {priceText}");
                    }
                }
                if (!string.IsNullOrEmpty(it.Notes))
                    b.Line($"   -> {it.Notes}");
            }
        }
        b.Rule();

        // Total (Only on Customer copy)
        if (!isChefCopy)
        {
            b.Bold().TwoColumn("TOTAL", order.Total.ToString("0.00")).Bold(false);
            b.AlignCenter().Line("").Line("Thank you for your order!").Line("");
        }
        else
        {
            b.AlignCenter().Line("").Line("PLEASE PREPARE").Line("");
        }

        b.Feed(6).Cut();
        return b.Build();
    }

    /// <summary>For the "Test printer" admin endpoint.</summary>
    public async Task TestAsync()
    {
        var fake = new Order
        {
            ShortCode = "A999",
            CreatedAt = DateTimeOffset.UtcNow,
            Total = 99.99m,
            Items = [new OrderItem { NameSnapshot = "TEST ITEM", UnitPrice = 99.99m, Qty = 1 }],
        };
        await TryPrintAsync(fake);
    }
    public async Task PrintBytesAsync(byte[] bytes, CancellationToken ct = default)
    {
        if (!_enabled)
        {
            log.LogInformation("Printer disabled. Would send {Length} bytes.", bytes.Length);
            return;
        }

        await _lock.WaitAsync(ct);
        try
        {
            await Task.Run(() => WriteToPort(bytes), ct);
        }
        finally
        {
            _lock.Release();
        }
    }
}