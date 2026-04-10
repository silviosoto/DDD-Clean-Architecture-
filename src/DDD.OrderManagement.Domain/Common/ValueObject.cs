// =============================================================================
// CONCEPTO DDD: VALUE OBJECT (Objeto de Valor)
// =============================================================================
// Un Value Object es un objeto que se define por sus ATRIBUTOS y NO tiene
// identidad propia. Dos Value Objects son iguales si todos sus atributos son
// iguales (igualdad estructural).
//
// Características clave:
//   1. INMUTABLES: No cambian después de ser creados.
//   2. Sin identidad propia: No tienen un ID.
//   3. Reemplazables: Para "cambiar" un VO, se crea uno nuevo.
//
// Ejemplos reales:
//   - Dinero (100 USD == 100 USD, sin importar cuál billete)
//   - Dirección (Calle 123, Bogotá)
//   - Fecha de nacimiento
//   - Coordenadas GPS
//
// En código: Comparamos todos los atributos que los "componen".
// =============================================================================

namespace DDD.OrderManagement.Domain.Common;

/// <summary>
/// Clase base para todos los Value Objects del dominio.
/// Las clases hijas implementan GetAtomicValues() para definir qué atributos
/// determinan la igualdad.
/// </summary>
public abstract class ValueObject
{
    // Método abstracto que las subclases DEBEN implementar.
    // Retorna los valores que componen este objeto.
    protected abstract IEnumerable<object> GetAtomicValues();

    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType()) return false;

        // Comparamos elemento a elemento los valores atómicos
        var other = (ValueObject)obj;
        return GetAtomicValues().SequenceEqual(other.GetAtomicValues());
    }

    public override int GetHashCode()
    {
        // Combinamos el hash de todos los valores atómicos
        return GetAtomicValues()
            .Aggregate(17, (current, value) => current * 23 + (value?.GetHashCode() ?? 0));
    }

    public static bool operator ==(ValueObject? left, ValueObject? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ValueObject? left, ValueObject? right)
        => !(left == right);
}
