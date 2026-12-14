// SettingsDto.cs
namespace Takeaway.Api.Dtos;

public record SettingsDto(
    string StoreName, string Currency, decimal TaxRate,
    bool TaxInclusive, string? ReceiptFooter);