// =============================================================================
// CONCEPTO DDD: ENTITY (Entidad)
// =============================================================================
// Una Entidad es un objeto que tiene una IDENTIDAD única que persiste a lo
// largo del tiempo. Dos entidades son iguales si tienen el mismo ID,
// incluso si sus atributos cambian.
//
// Ejemplo real: Una persona es una entidad. Si cambia su nombre o dirección,
// sigue siendo la misma persona porque tiene la misma identidad (DNI).
//
// En código: Usamos una clase base genérica para reutilizar la lógica de
// identidad en todas las entidades del dominio.
// =============================================================================

namespace DDD.OrderManagement.Domain.Common;

/// <summary>
/// Clase base para todas las Entidades del dominio.
/// TId es el tipo del identificador (puede ser Guid, int, un Value Object, etc.)
/// </summary>
public abstract class Entity<TId>
{
    // El ID es inmutable después de la creación (set privado)
    public TId Id { get; private set; }

    // Constructor protegido: solo las clases hijas pueden crear entidades
    protected Entity(TId id)
    {
        Id = id;
    }

    // =========================================================================
    // Sobrescribimos Equals y GetHashCode para que la igualdad se base en el ID
    // y NO en la referencia de memoria (comportamiento por defecto en C#)
    // =========================================================================
    public override bool Equals(object? obj)
    {
        if (obj is not Entity<TId> other) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        return Id!.Equals(other.Id);
    }

    public override int GetHashCode() => Id!.GetHashCode();

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
        => !(left == right);
}
