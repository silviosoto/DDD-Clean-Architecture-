// =============================================================================
// COMMAND: PlaceOrderCommand
// =============================================================================
// Command para crear un nuevo pedido con sus ítems.
// Este command es enviado desde el Controller al Mediator MediatR.
// =============================================================================

using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.DTOs;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.PlaceOrder;

/// <summary>
/// Command para crear un nuevo pedido.
/// Implementa ICommand para que CachingBehavior no lo cachee.
/// </summary>
public record PlaceOrderCommand(
    Guid CustomerId,
    string Street,
    string City,
    string Country,
    string ZipCode,
    string? Notes,
    List<OrderItemRequest> Items
) : IRequest<OrderResponse>, ICommand;
