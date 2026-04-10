// =============================================================================
// CONCEPTO DDD: REPOSITORY (Repositorio)
// =============================================================================
// El Repository es una abstracción que SIMULA una colección en memoria de
// Aggregates, ocultando los detalles de persistencia (SQL, NoSQL, archivos, etc.)
//
// REGLAS FUNDAMENTALES del Repository en DDD:
//   1. Solo existe un Repository por Aggregate Root (no por entidad).
//      ✅ IOrderRepository (para Order, el Aggregate Root)
//      ❌ IOrderItemRepository (los ítems se acceden a través de Order)
//
//   2. La INTERFAZ vive en el Dominio (aquí).
//      La IMPLEMENTACIÓN vive en Infraestructura.
//      Esto es la Inversión de Dependencias (D de SOLID).
//
//   3. Los métodos del Repository trabajan con Aggregates completos.
//
// Por qué la interfaz está en el Dominio:
//   - El Dominio define lo que NECESITA (el contrato)
//   - La Infraestructura provee la implementación concreta
//   - El Dominio NUNCA depende de la Infraestructura (Dependency Inversion)
// =============================================================================

using DDD.OrderManagement.Domain.Aggregates;
using DDD.OrderManagement.Domain.ValueObjects;

namespace DDD.OrderManagement.Domain.Repositories;

/// <summary>
/// Contrato del repositorio para el Aggregate Order.
/// El Dominio define qué operaciones necesita; la Infraestructura las implementa.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Obtiene un pedido por su ID.
    /// Retorna null si no existe (preferible a lanzar excepción aquí).
    /// </summary>
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todos los pedidos de un cliente específico.
    /// </summary>
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(CustomerId customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persiste un nuevo pedido.
    /// </summary>
    Task AddAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza un pedido existente.
    /// </summary>
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si existe un pedido con el ID dado.
    /// </summary>
    Task<bool> ExistsAsync(OrderId id, CancellationToken cancellationToken = default);
}
