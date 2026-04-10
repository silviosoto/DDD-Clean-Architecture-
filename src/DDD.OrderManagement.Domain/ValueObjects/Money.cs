// =============================================================================
// VALUE OBJECT: Money (Dinero)
// =============================================================================
// Money es un Value Object clásico de DDD. Encapsula la lógica de validación
// y las operaciones relacionadas con dinero.
//
// Por qué es un Value Object y NO una Entidad:
//   - 100 COP es 100 COP, sin importar de "dónde vino"
//   - No tiene identidad propia (no necesita un ID)
//   - Son intercambiables: dos Money de 50 COP son exactamente iguales
//
// Beneficio: La lógica de validación y operaciones está encapsulada aquí.
// No hay código de validación disperso por todos lados.
// =============================================================================

using DDD.OrderManagement.Domain.Common;

namespace DDD.OrderManagement.Domain.ValueObjects;

/// <summary>
/// Representa un valor monetario con su moneda.
/// Inmutable por diseño: para "cambiar" el monto, se crea un nuevo Money.
/// </summary>
public class Money : ValueObject
{
    /// <summary>Monto en la moneda indicada.</summary>
    public decimal Amount { get; }

    /// <summary>Código ISO 4217 de la moneda (ej: "COP", "USD", "EUR").</summary>
    public string Currency { get; }

    // Constructor privado fuerza el uso del método factory
    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Factory Method: Crea un Money validando las reglas de negocio.
    /// Así centralizamos la validación en un solo lugar.
    /// </summary>
    public static Money Create(decimal amount, string currency)
    {
        // Invariante: El monto no puede ser negativo
        if (amount < 0)
            throw new ArgumentException("El monto de dinero no puede ser negativo.", nameof(amount));

        // Invariante: La moneda no puede estar vacía
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("La moneda no puede estar vacía.", nameof(currency));

        return new Money(amount, currency.ToUpperInvariant());
    }

    /// <summary>Suma dos Money de la misma moneda.</summary>
    public Money Add(Money other)
    {
        // Invariante: No se pueden sumar monedas diferentes
        if (Currency != other.Currency)
            throw new InvalidOperationException($"No se puede sumar {Currency} con {other.Currency}.");

        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>Multiplica el monto por una cantidad (ej: precio x unidades).</summary>
    public Money Multiply(int multiplier)
    {
        if (multiplier < 0)
            throw new ArgumentException("El multiplicador no puede ser negativo.");

        return new Money(Amount * multiplier, Currency);
    }

    /// <summary>Constante útil para representar cero pesos colombianos.</summary>
    public static Money ZeroCOP() => new(0, "COP");

    // Define qué atributos determinan la igualdad de este Value Object
    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}
