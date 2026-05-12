// =============================================================================
// QUERY: GetCustomerOrdersQuery
// =============================================================================
using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.DTOs;
using MediatR;

namespace DDD.OrderManagement.Application.Queries.GetCustomerOrders;

public record GetCustomerOrdersQuery(Guid CustomerId) : IRequest<IReadOnlyList<OrderResponse>>, IQuery;
