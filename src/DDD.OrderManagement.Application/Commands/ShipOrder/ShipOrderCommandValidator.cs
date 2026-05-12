// =============================================================================
// VALIDATOR: ShipOrderCommandValidator
// =============================================================================
using FluentValidation;

namespace DDD.OrderManagement.Application.Commands.ShipOrder;

public class ShipOrderCommandValidator : AbstractValidator<ShipOrderCommand>
{
    public ShipOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId es requerido");

        RuleFor(x => x.TrackingNumber)
            .NotEmpty().WithMessage("TrackingNumber es requerido")
            .MaximumLength(100).WithMessage("TrackingNumber no puede exceder 100 caracteres");
    }
}
