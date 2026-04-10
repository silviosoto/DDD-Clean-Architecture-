// =============================================================================
// CONCEPTO DDD: AGGREGATE ROOT (Raíz del Agregado)
// =============================================================================
// Un Aggregate es un grupo de objetos del dominio (Entidades + Value Objects)
// que se tratan como UNA UNIDAD para propósitos de cambio de datos.
//
// El AGGREGATE ROOT es la entidad principal que actúa como punto de entrada
// a todos los objetos dentro del Aggregate. Las reglas clave son:
//
//   1. Solo se accede al Aggregate a través de su Root.
//   2. El Root garantiza la INVARIANTES (reglas de negocio) del Aggregate.
//   3. Las referencias externas solo pueden apuntar al Root, no a objetos internos.
//   4. El Root es responsable de recolectar y publicar Domain Events.
//
// En nuestro ejemplo: Order es el Aggregate Root.
// OrderItem es una entidad DENTRO del Aggregate; nunca se accede directamente.
// =============================================================================

namespace DDD.OrderManagement.Domain.Common;

/// <summary>
/// Clase base para Aggregate Roots.
/// Extiende Entity y agrega la capacidad de manejar Domain Events.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>
{
    // Lista privada de eventos pendientes (aún no publicados)
    private readonly List<IDomainEvent> _domainEvents = new();

    // Colección de solo lectura para exponer eventos sin permitir modificación externa
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected AggregateRoot(TId id) : base(id) { }

    /// <summary>
    /// Registra un Domain Event para ser publicado después de persistir el Aggregate.
    /// Las clases hijas llaman a este método cuando algo importante ocurre.
    /// </summary>
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Limpia los eventos después de que fueron procesados/publicados.
    /// La Infrastructure llama esto después de persistir exitosamente.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
