namespace Takeaway.Api.Dtos;

public record OpenShiftRequest(decimal OpeningFloat, string? Notes);
public record CloseShiftRequest(decimal ClosingCash, string? Notes);
public record ShiftDto(
    Guid Id, Guid OpenedBy, Guid? ClosedBy,
    DateTimeOffset OpenedAt, DateTimeOffset? ClosedAt,
    decimal OpeningFloat, decimal? ClosingCash, string? Notes,
    int OrderCount, decimal TotalSales);