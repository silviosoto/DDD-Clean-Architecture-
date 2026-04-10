// =============================================================================
// INFRASTRUCTURE: InMemoryOrderRepository
// =============================================================================
// Esta es la IMPLEMENTACIÓN concreta del IOrderRepository definido en el Dominio.
//
// En este ejemplo usamos un diccionario en memoria para simplicidad.
// En producción, esta implementación usaría:
//   - Entity Framework Core (SQL Server, PostgreSQL, etc.)
//   - MongoDB Driver
//   - Dapper
//   - etc.
//
// CLAVE: El Dominio solo conoce la interfaz IOrderRepository.
// Este archivo existe en Infraestructura y el Dominio NUNCA lo referencia.
// Esto es la INVERSIÓN DE DEPENDENCIAS en acción.
//
// Dependency Injection en Program.cs conecta la interfaz con la implementación:
//   services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
// =============================================================================

using DDD.OrderManagement.Domain.Aggregates;
using DDD.OrderManagement.Domain.Repositories;
using DDD.OrderManagement.Domain.ValueObjects;

namespace DDD.OrderManagement.Infrastructure.Persistence;

/// <summary>
/// Implementación en memoria del repositorio de pedidos.
/// Útil para tests y para aprender DDD sin configurar una base de datos.
/// En producción se reemplazaría por EfOrderRepository o MongoOrderRepository.
/// </summary>
public class InMemoryOrderRepository : IOrderRepository
{
    // Almacenamiento en memoria: ID → Order
    // En producción: DbContext de EF Core o conexión a MongoDB
    private readonly Dictionary<Guid, Order> _store = new();

    // Lock para thread-safety (necesario al usar un Dictionary compartido)
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default)
    {
        // Simulamos la latencia de una base de datos real
        await Task.Delay(1, cancellationToken);

        _store.TryGetValue(id.Value, out var order);
        return order;
    }

    public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        CustomerId customerId,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken);

        var orders = _store.Values
            .Where(o => o.CustomerId == customerId)
            .ToList()
            .AsReadOnly();

        return orders;
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            await Task.Delay(1, cancellationToken);
            _store[order.Id.Value] = order;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            await Task.Delay(1, cancellationToken);

            if (!_store.ContainsKey(order.Id.Value))
                throw new KeyNotFoundException($"No se encontró el pedido {order.Id}");

            _store[order.Id.Value] = order;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> ExistsAsync(OrderId id, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken);
        return _store.ContainsKey(id.Value);
    }

    /// <summary>Para testing: retorna el número de pedidos almacenados.</summary>
    public int Count => _store.Count;
}
