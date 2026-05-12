// =============================================================================
// HANDLER: ShipOrderCommandHandler
// =============================================================================
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.ShipOrder;

public class ShipOrderCommandHandler : IRequestHandler<ShipOrderCommand, OrderResponse>
{
    private readonly OrderService _orderService;

    public ShipOrderCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderResponse> Handle(ShipOrderCommand request, CancellationToken cancellationToken)
    {
        return await _orderService.ShipOrderAsync(request, cancellationToken);
    }
}
