namespace Takeaway.Api.Entities;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ShortCode { get; set; } = "";
    public DateOnly BusinessDay { get; set; }
    public string Status { get; set; } = "new";
    public Guid? ShiftId { get; set; }
    public Guid CreatedBy { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PrintedAt { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }
    public DateTimeOffset? CollectedAt { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }

    public List<OrderItem> Items { get; set; } = new();
    public string? PaymentMethod { get; set; } // "Cash" or "Card"
    // DO NOT PUT SelectedModifiers HERE!
}