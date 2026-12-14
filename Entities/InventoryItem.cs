namespace Takeaway.Api.Entities;

public class InventoryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ItemNumber { get; set; } = ""; // Unique ID
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string? Barcode { get; set; }

    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }

    public decimal OpeningStock { get; set; }
    public decimal QuantityInStock { get; set; }

    public decimal ReorderLevel { get; set; }
    public decimal ReorderQuantity { get; set; }

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}