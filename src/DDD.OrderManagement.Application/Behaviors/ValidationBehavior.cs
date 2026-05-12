// =============================================================================
// BEHAVIOR: ValidationBehavior
// =============================================================================
// Behavior que valida automáticamente comandos usando FluentValidation.
// Se ejecuta ANTES de que el handler procese la solicitud.
// =============================================================================

using FluentValidation;
using MediatR;

namespace DDD.OrderManagement.Application.Behaviors;

/// <summary>
/// Behavior de MediatR que ejecuta validación automática con FluentValidation.
/// Si hay errores de validación, lanza ValidationException.
/// </summary>
/// <typeparam name="TRequest">Tipo de comando o query</typeparam>
/// <typeparam name="TResponse">Tipo de respuesta</typeparam>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Si no hay validadores registrados para este tipo, pasar directo
        if (!_validators.Any())
            return await next();

        // Ejecutar todas las validaciones
        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // Agregar todos los errores
        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        // Si hay errores, lanzar excepción
        if (failures.Any())
        {
            throw new ValidationException("Errores de validación", failures);
        }

        return await next();
    }
}
