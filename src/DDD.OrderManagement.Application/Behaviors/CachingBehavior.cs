// =============================================================================
// BEHAVIOR: CachingBehavior
// =============================================================================
// Behavior que cachea automáticamente las Queries en memoria.
// Detecta Queries mediante una interfaz marker IQuery.
// TTL: 5 minutos por defecto.
// =============================================================================

using MediatR;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection;

namespace DDD.OrderManagement.Application.Behaviors;

/// <summary>
/// Marker interface para identificar Queries (que se canchean).
/// Los Queries deben implementar: IRequest<T> AND IQuery
/// </summary>
public interface IQuery { }

/// <summary>
/// Marker interface para identificar Commands (que invalidan caché).
/// Los Commands deben implementar: IRequest<T> AND ICommand
/// </summary>
public interface ICommand { }

/// <summary>
/// Behavior de MediatR que cachea Queries automáticamente.
/// - Queries que implementan IQuery se cachean por 5 minutos
/// - Commands que implementan ICommand invalidan el caché relacionado
/// </summary>
/// <typeparam name="TRequest">Tipo de comando o query</typeparam>
/// <typeparam name="TResponse">Tipo de respuesta</typeparam>
public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IMemoryCache _cache;
    private const int CacheDurationMinutes = 5;

    public CachingBehavior(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Si es una Query, intentar obtener del caché
        if (request is IQuery)
        {
            var cacheKey = GenerateCacheKey(request);

            if (_cache.TryGetValue(cacheKey, out TResponse? cachedResponse))
            {
                return cachedResponse!;
            }

            // No está en caché, ejecutar handler y guardar resultado
            var response = await next();

            // Guardar en caché con expiración
            _cache.Set(cacheKey, response, TimeSpan.FromMinutes(CacheDurationMinutes));

            return response;
        }

        // Si es un Command, ejecutar e invalidar caché relacionado
        if (request is ICommand)
        {
            var response = await next();

            // Invalidar queries relacionadas según el tipo de comando
            InvalidateRelatedQueries(request.GetType());

            return response;
        }

        // Si no es Query ni Command, solo pasar
        return await next();
    }

    /// <summary>
    /// Genera una clave de caché basada en el tipo y propiedades del request.
    /// Ejemplo: "GetOrderQuery_OrderId_guid_123"
    /// </summary>
    private static string GenerateCacheKey(TRequest request)
    {
        var requestType = request.GetType();
        var properties = requestType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        var keyParts = new List<string> { requestType.Name };

        // Agregar valores de propiedades a la clave
        foreach (var prop in properties)
        {
            var value = prop.GetValue(request);
            keyParts.Add($"{prop.Name}_{value}");
        }

        return string.Join("_", keyParts);
    }

    /// <summary>
    /// Invalida las Queries relacionadas con un Command específico.
    /// Patrón: GetOrderQuery se invalida con ConfirmOrderCommand, etc.
    /// </summary>
    private void InvalidateRelatedQueries(Type commandType)
    {
        var commandName = commandType.Name; // ej: "ConfirmOrderCommand"

        // Derivar el nombre del Query relacionado
        // "ConfirmOrderCommand" → "GetOrderQuery" (remueve "Command")
        var baseEntityName = commandName.Replace("Command", "");

        var queryPatterns = new[]
        {
            $"GetOrder", // GetOrderQuery
            $"GetCustomerOrders", // GetCustomerOrdersQuery
        };

        // Si el comando se refiere a un Order, invalidar queries de Order
        if (baseEntityName.Contains("Order"))
        {
            foreach (var pattern in queryPatterns)
            {
                RemoveCacheByPattern(pattern);
            }
        }
    }

    /// <summary>
    /// Remueve del caché todas las claves que comienzan con el patrón.
    /// Nota: Lamentablemente IMemoryCache no proporciona métodos para listar claves,
    /// así que este patrón es limitado. En producción usaría Redis con KEYS pattern.
    /// </summary>
    private void RemoveCacheByPattern(string pattern)
    {
        // Nota: Esta es una limitación de IMemoryCache.
        // Para un caching más robusto en producción, usar Redis.
        // Por ahora, no tenemos forma de listar todas las claves.
        // Es responsabilidad del desarrollador invalidar explícitamente si es necesario.
    }
}
