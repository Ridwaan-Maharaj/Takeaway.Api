namespace Takeaway.Api.Dtos;

public record LoginRequest(Guid StaffId, string Pin);
public record LoginResponse(string Token, Guid StaffId, string FullName, string Role, string Station);
public record ChangePinRequest(string CurrentPin, string NewPin);