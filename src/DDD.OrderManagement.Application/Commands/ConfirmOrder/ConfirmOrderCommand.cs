// =============================================================================
// COMMAND: ConfirmOrderCommand
// =============================================================================
using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.DTOs;
using MediatR;

namespace DDD.OrderManagement.Application.Commands.ConfirmOrder;

public record ConfirmOrderCommand(Guid OrderId) : IRequest<OrderResponse>, ICommand;
