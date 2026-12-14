using Takeaway.Api.Entities;

namespace Takeaway.Api.Dtos;

public record CategoryDto(Guid Id, string Name, int SortOrder, bool Active);

public record MenuItemDto(
    Guid Id,
    Guid? CategoryId,
    string Name,
    string? Description,
    decimal Price,
    string? ImagePath,
    bool Available,
    int SortOrder,
    List<ModifierOption>? AvailableModifiers,
    bool SendToKitchen
);

public record MenuItemUpsertRequest(
    Guid? CategoryId,
    string Name,
    string? Description,
    decimal Price,
    bool Available,
    int SortOrder,
    List<ModifierOption>? AvailableModifiers,
    bool SendToKitchen
);

public record CategoryUpsertRequest(string Name, int SortOrder, bool Active);