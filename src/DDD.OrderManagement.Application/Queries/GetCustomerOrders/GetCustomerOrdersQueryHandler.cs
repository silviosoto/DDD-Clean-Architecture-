// =============================================================================
// HANDLER: GetCustomerOrdersQueryHandler
// =============================================================================
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using MediatR;

namespace DDD.OrderManagement.Application.Queries.GetCustomerOrders;

public class GetCustomerOrdersQueryHandler : IRequestHandler<GetCustomerOrdersQuery, IReadOnlyList<OrderResponse>>
{
    private readonly OrderService _orderService;

    public GetCustomerOrdersQueryHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IReadOnlyList<OrderResponse>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
    {
        return await _orderService.GetCustomerOrdersAsync(request.CustomerId, cancellationToken);
    }
}
