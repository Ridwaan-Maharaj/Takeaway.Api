using Takeaway.Api.Entities;

public class MenuItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CategoryId { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }          // "menu/burger-9f3a.jpg"
    public bool Available { get; set; } = true;
    public DateTimeOffset? ArchivedAt { get; set; }
    public int SortOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public List<ModifierOption> AvailableModifiers { get; set; } = new();
    public bool SendToKitchen { get; set; } = true;

}