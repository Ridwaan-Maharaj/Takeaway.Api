public class Shift
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OpenedBy { get; set; }
    public Guid? ClosedBy { get; set; }
    public DateTimeOffset OpenedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ClosedAt { get; set; }
    public decimal OpeningFloat { get; set; }
    public decimal? ClosingCash { get; set; }
    public string? Notes { get; set; }
}