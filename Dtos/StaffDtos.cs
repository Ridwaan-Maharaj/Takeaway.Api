// StaffDtos.cs
namespace Takeaway.Api.Dtos;

public record StaffDto(Guid Id, string FullName, string? Email, string Role, string Station, bool Active);
public record CreateStaffRequest(string FullName, string? Email, string Pin, string Role, string Station);
public record UpdateStaffRequest(string FullName, string? Email, string Role, string Station, bool Active);
public record ResetPinRequest(string NewPin);

