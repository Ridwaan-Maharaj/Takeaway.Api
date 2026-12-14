namespace Takeaway.Api.Entities;

public class Staff
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string PinHash { get; set; } = "";
    public string Role { get; set; } = "staff";      // "staff" | "admin"
    public bool Active { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string Station { get; set; } = "All"; // "All", "Back", "Front" <-- ADD THIS
}