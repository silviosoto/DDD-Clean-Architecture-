// =============================================================================
// VALIDATOR: PlaceOrderCommandValidator
// =============================================================================
// Validador de FluentValidation para PlaceOrderCommand.
// Valida que los campos requeridos sean válidos.
// =============================================================================

using FluentValidation;

namespace DDD.OrderManagement.Application.Commands.PlaceOrder;

/// <summary>
/// Validador para PlaceOrderCommand usando FluentValidation.
/// Se ejecuta automáticamente en ValidationBehavior.
/// </summary>
public class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("CustomerId es requerido");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street es requerido")
            .MaximumLength(255).WithMessage("Street no puede exceder 255 caracteres");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City es requerido")
            .MaximumLength(100).WithMessage("City no puede exceder 100 caracteres");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country es requerido")
            .MaximumLength(100).WithMessage("Country no puede exceder 100 caracteres");

        RuleFor(x => x.ZipCode)
            .NotEmpty().WithMessage("ZipCode es requerido")
            .MaximumLength(20).WithMessage("ZipCode no puede exceder 20 caracteres");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Items es requerido")
            .Must(items => items.Count > 0).WithMessage("Al menos un item es requerido");

        RuleForEach(x => x.Items)
            .ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId)
                    .NotEmpty().WithMessage("ProductId es requerido");

                item.RuleFor(i => i.ProductName)
                    .NotEmpty().WithMessage("ProductName es requerido")
                    .MaximumLength(255).WithMessage("ProductName no puede exceder 255 caracteres");

                item.RuleFor(i => i.Quantity)
                    .GreaterThan(0).WithMessage("Quantity debe ser mayor que 0");

                item.RuleFor(i => i.UnitPrice)
                    .GreaterThan(0).WithMessage("UnitPrice debe ser mayor que 0");

                item.RuleFor(i => i.Currency)
                    .NotEmpty().WithMessage("Currency es requerido")
                    .Length(3).WithMessage("Currency debe ser un código ISO de 3 caracteres (ej: USD, COP)");
            });
    }
}
