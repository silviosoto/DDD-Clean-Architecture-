// =============================================================================
// BEHAVIOR: LoggingBehavior
// =============================================================================
// Behavior transversal que registra todos los comandos y queries.
// Se ejecuta ANTES y DESPUÉS de cada operación.
// =============================================================================

using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace DDD.OrderManagement.Application.Behaviors;

/// <summary>
/// Behavior de MediatR que registra inicio, fin y duración de todas las operaciones.
/// </summary>
/// <typeparam name="TRequest">Tipo de comando o query</typeparam>
/// <typeparam name="TResponse">Tipo de respuesta</typeparam>
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var requestId = Guid.NewGuid();

        _logger.LogInformation(
            "Request iniciada - Id: {RequestId}, Tipo: {RequestName}",
            requestId, requestName);

        var timer = Stopwatch.StartNew();

        try
        {
            var response = await next();
            timer.Stop();

            _logger.LogInformation(
                "Request completada - Id: {RequestId}, Tipo: {RequestName}, Duración: {Duration}ms",
                requestId, requestName, timer.ElapsedMilliseconds);

            // Alertar si la operación tardó mucho
            if (timer.ElapsedMilliseconds > 1000)
            {
                _logger.LogWarning(
                    "Request lenta detectada - Id: {RequestId}, Tipo: {RequestName}, Duración: {Duration}ms",
                    requestId, requestName, timer.ElapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            timer.Stop();

            _logger.LogError(
                ex,
                "Request falló - Id: {RequestId}, Tipo: {RequestName}, Duración: {Duration}ms",
                requestId, requestName, timer.ElapsedMilliseconds);

            throw;
        }
    }
}
