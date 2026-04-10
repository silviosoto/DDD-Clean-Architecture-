// =============================================================================
// DOMAIN EXCEPTION: Excepciones del Dominio
// =============================================================================
// En DDD, las excepciones del dominio representan violaciones de las reglas
// de negocio (invariantes). Son distintas de las excepciones técnicas.
//
// ¿Por qué excepciones propias?
//   - Comunicamos claramente qué regla de negocio fue violada
//   - Podemos capturarlas de forma específica en Application Layer
//   - No mezclamos problemas de negocio con problemas técnicos
// =============================================================================

namespace DDD.OrderManagement.Domain.Exceptions;

/// <summary>
/// Excepción base para todas las violaciones de reglas de negocio del dominio.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

/// <summary>
/// Se lanza cuando se intenta modificar un pedido en un estado que no lo permite.
/// Ejemplo: Intentar agregar items a un pedido ya enviado.
/// </summary>
public class InvalidOrderStateException : DomainException
{
    public InvalidOrderStateException(string currentState, string attemptedAction)
        : base($"No se puede ejecutar '{attemptedAction}' en un pedido con estado '{currentState}'.") { }
}

/// <summary>
/// Se lanza cuando el pedido no tiene ítems al intentar confirmarlo.
/// </summary>
public class EmptyOrderException : DomainException
{
    public EmptyOrderException()
        : base("No se puede confirmar un pedido vacío. Debe tener al menos un ítem.") { }
}

/// <summary>
/// Se lanza cuando no se encuentra un pedido con el ID dado.
/// </summary>
public class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(Guid orderId)
        : base($"No se encontró el pedido con ID '{orderId}'.") { }
}
