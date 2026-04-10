// =============================================================================
// VALUE OBJECT: OrderId
// =============================================================================
// Un ID tipado es un patrón muy útil en DDD. En vez de usar "Guid" directamente,
// creamos un tipo específico para el ID de cada Aggregate.
//
// ¿Por qué? Para evitar errores como pasar un CustomerId donde se espera un OrderId.
// El compilador nos avisa si mezclamos IDs de diferentes tipos.
//
// Ejemplo de error que previene:
//   GetOrder(customerId);  // ERROR de compilación con IDs tipados!
//   GetOrder(orderId);     // CORRECTO
// =============================================================================

using DDD.OrderManagement.Domain.Common;

namespace DDD.OrderManagement.Domain.ValueObjects;

/// <summary>
/// Identificador único tipado para la entidad Order.
/// </summary>
public class OrderId : ValueObject
{
    public Guid Value { get; }

    private OrderId(Guid value)
    {
        Value = value;
    }

    /// <summary>Crea un nuevo OrderId con un GUID aleatorio.</summary>
    public static OrderId NewId() => new(Guid.NewGuid());

    /// <summary>Crea un OrderId desde un GUID existente (útil al cargar de DB).</summary>
    public static OrderId From(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("El ID del pedido no puede ser un GUID vacío.");

        return new OrderId(value);
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}

/// <summary>
/// Identificador único tipado para la entidad Customer.
/// </summary>
public class CustomerId : ValueObject
{
    public Guid Value { get; }

    private CustomerId(Guid value) => Value = value;

    public static CustomerId NewId() => new(Guid.NewGuid());
    public static CustomerId From(Guid value) => new(value);

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }
}

/// <summary>
/// Identificador único tipado para el producto dentro de un OrderItem.
/// </summary>
public class ProductId : ValueObject
{
    public Guid Value { get; }

    private ProductId(Guid value) => Value = value;

    public static ProductId NewId() => new(Guid.NewGuid());
    public static ProductId From(Guid value) => new(value);

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }
}
