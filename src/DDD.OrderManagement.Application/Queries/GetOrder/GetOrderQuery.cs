// =============================================================================
// QUERY: GetOrderQuery
// =============================================================================
// Query para obtener un pedido por ID.
// Implementa IQuery para que CachingBehavior lo cachee por 5 minutos.
// =============================================================================

using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.DTOs;
using MediatR;

namespace DDD.OrderManagement.Application.Queries.GetOrder;

/// <summary>
/// Query para obtener un pedido específico.
/// Implementa IQuery para activar el caching automático.
/// </summary>
public record GetOrderQuery(Guid OrderId) : IRequest<OrderResponse>, IQuery;
