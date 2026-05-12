// =============================================================================
// HANDLER: CancelOrderCommandHandler
// =============================================================================
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.CancelOrder;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, OrderResponse>
{
    private readonly OrderService _orderService;

    public CancelOrderCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderResponse> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        return await _orderService.CancelOrderAsync(request, cancellationToken);
    }
}
