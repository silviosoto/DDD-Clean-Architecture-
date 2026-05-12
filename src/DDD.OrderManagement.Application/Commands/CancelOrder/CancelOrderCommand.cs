// =============================================================================
// COMMAND: CancelOrderCommand
// =============================================================================
using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.DTOs;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.CancelOrder;

public record CancelOrderCommand(Guid OrderId, string Reason) : IRequest<OrderResponse>, ICommand;
