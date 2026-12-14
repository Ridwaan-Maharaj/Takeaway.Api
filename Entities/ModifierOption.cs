namespace Takeaway.Api.Entities;

public class ModifierOption
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; } = 0; // 0 if it's free (e.g. Extra Sauce)
}