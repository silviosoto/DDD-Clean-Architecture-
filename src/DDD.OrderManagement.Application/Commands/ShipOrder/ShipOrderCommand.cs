// =============================================================================
// COMMAND: ShipOrderCommand
// =============================================================================
using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.DTOs;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.ShipOrder;

public record ShipOrderCommand(Guid OrderId, string TrackingNumber) : IRequest<OrderResponse>, ICommand;
