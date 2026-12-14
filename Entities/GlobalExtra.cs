namespace Takeaway.Api.Entities;

public class GlobalExtra
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}