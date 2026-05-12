// =============================================================================
// HANDLER: GetOrderQueryHandler
// =============================================================================
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using MediatR;

namespace DDD.OrderManagement.Application.Queries.GetOrder;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderResponse>
{
    private readonly OrderService _orderService;

    public GetOrderQueryHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderResponse> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        return await _orderService.GetOrderAsync(request.OrderId, cancellationToken);
    }
}
