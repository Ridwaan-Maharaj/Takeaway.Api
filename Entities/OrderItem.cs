using Takeaway.Api.Entities;

public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid? MenuItemId { get; set; }
    public string NameSnapshot { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Qty { get; set; }
    public decimal LineTotal { get; private set; }    // computed on save
    public string? Notes { get; set; }
    public int SortOrder { get; set; }
    public List<ModifierOption> SelectedModifiers { get; set; } = new();
    public bool SendToKitchen { get; set; } = true;

}