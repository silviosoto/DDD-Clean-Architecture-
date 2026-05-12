// =============================================================================
// HANDLER: ConfirmOrderCommandHandler
// =============================================================================
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.ConfirmOrder;

public class ConfirmOrderCommandHandler : IRequestHandler<ConfirmOrderCommand, OrderResponse>
{
    private readonly OrderService _orderService;

    public ConfirmOrderCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderResponse> Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
        return await _orderService.ConfirmOrderAsync(request, cancellationToken);
    }
}
