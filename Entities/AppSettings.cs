public class AppSettings
{
    public int Id { get; set; } = 1;
    public string StoreName { get; set; } = "Takeaway";
    public string Currency { get; set; } = "ZAR";
    public decimal TaxRate { get; set; }
    public bool TaxInclusive { get; set; } = true;
    public string? ReceiptFooter { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}