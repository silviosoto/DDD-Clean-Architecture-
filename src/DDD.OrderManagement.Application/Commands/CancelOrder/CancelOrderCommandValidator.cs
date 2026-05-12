// =============================================================================
// VALIDATOR: CancelOrderCommandValidator
// =============================================================================
using FluentValidation;

namespace DDD.OrderManagement.Application.Commands.CancelOrder;

public class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId es requerido");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason es requerido")
            .MaximumLength(500).WithMessage("Reason no puede exceder 500 caracteres");
    }
}
