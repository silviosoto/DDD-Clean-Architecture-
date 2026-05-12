// =============================================================================
// HANDLER: PlaceOrderCommandHandler
// =============================================================================
// Handler que procesa el PlaceOrderCommand.
// Delega a OrderService para orquestar la lógica de dominio.
// =============================================================================

using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.PlaceOrder;

/// <summary>
/// Handler que procesa el command de crear un nuevo pedido.
/// Delega la orquestación a OrderService.
/// </summary>
public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, OrderResponse>
{
    private readonly OrderService _orderService;

    public PlaceOrderCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderResponse> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        return await _orderService.PlaceOrderAsync(request, cancellationToken);
    }
}
