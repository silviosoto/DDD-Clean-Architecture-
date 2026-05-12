// =============================================================================
// VALIDATOR: ConfirmOrderCommandValidator
// =============================================================================
using FluentValidation;

namespace DDD.OrderManagement.Application.Commands.ConfirmOrder;

public class ConfirmOrderCommandValidator : AbstractValidator<ConfirmOrderCommand>
{
    public ConfirmOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId es requerido");
    }
}
