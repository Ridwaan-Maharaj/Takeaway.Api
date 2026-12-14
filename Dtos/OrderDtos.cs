using Takeaway.Api.Entities;

namespace Takeaway.Api.Dtos;

public record CreateOrderItemRequest(
    Guid? MenuItemId,
    string Name,
    decimal UnitPrice,
    int Qty,
    string? Notes,
    List<ModifierOption>? Modifiers,
    bool SendToKitchen
);

public record CreateOrderRequest(List<CreateOrderItemRequest> Items, string? Notes, string? PaymentMethod);

public record OrderItemDto(
    Guid Id,
    string Name,
    decimal UnitPrice,
    int Qty,
    decimal LineTotal,
    string? Notes,
    List<ModifierOption>? Modifiers,
    bool SendToKitchen
);

public record OrderDto(
    Guid Id,
    string ShortCode,
    string Status,
    decimal Subtotal,
    decimal Total,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PrintedAt,
    DateTimeOffset? ReadyAt,
    DateTimeOffset? CollectedAt,
    DateTimeOffset? CancelledAt,
    string? PaymentMethod,
    List<OrderItemDto> Items);

public record UpdateStatusRequest(string Status);