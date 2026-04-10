// =============================================================================
// CONCEPTO DDD: DOMAIN EVENTS (Eventos de Dominio)
// =============================================================================
// Los Domain Events representan algo que OCURRIÓ en el dominio y que es
// relevante para el negocio. Son hechos del pasado (siempre en pasado).
//
// ¿Para qué sirven?
//   - Desacoplar partes del sistema (quien publica no sabe quién escucha)
//   - Disparar efectos secundarios cuando algo importante pasa
//   - Mantener la consistencia entre Aggregates
//
// Ejemplos: PedidoCreado, PedidoEnviado, UsuarioRegistrado, PagoAprobado
//
// En este ejemplo, cuando se crea un pedido, levantamos el evento "OrderPlaced"
// y cuando se cancela, levantamos "OrderCancelled". Los handlers reaccionan
// a estos eventos (p.ej. enviar email, actualizar inventario, etc.)
// =============================================================================

namespace DDD.OrderManagement.Domain.Common;

/// <summary>
/// Interfaz marcador para todos los Domain Events.
/// Contiene la fecha y hora en que ocurrió el evento (siempre pasado).
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Cuándo ocurrió este evento (UTC).
    /// </summary>
    DateTime OccurredOn { get; }
}

/// <summary>
/// Clase base opcional para Domain Events con comportamiento común.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <summary>Cuándo ocurrió este evento (UTC).</summary>
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
