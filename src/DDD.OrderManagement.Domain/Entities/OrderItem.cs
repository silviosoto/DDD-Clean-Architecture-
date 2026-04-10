// =============================================================================
// ENTITY DENTRO DEL AGGREGATE: OrderItem
// =============================================================================
// OrderItem es una entidad que VIVE DENTRO del Aggregate Order.
// No existe de forma independiente: solo tiene sentido "dentro" de un pedido.
//
// Reglas importantes:
//   - No se puede acceder a OrderItem directamente desde afuera del Aggregate.
//   - Order (el Aggregate Root) controla la creación y modificación de items.
//   - OrderItem tiene su propio ID (es una entidad, no un Value Object) porque
//     necesitamos identificar items individuales dentro del pedido.
// =============================================================================

using DDD.OrderManagement.Domain.Common;
using DDD.OrderManagement.Domain.ValueObjects;

namespace DDD.OrderManagement.Domain.Entities;

/// <summary>
/// Representa un ítem (línea) dentro de un pedido.
/// Es una entidad dentro del Aggregate Order.
/// </summary>
public class OrderItem : Entity<Guid>
{
    /// <summary>ID del producto que se está pidiendo.</summary>
    public ProductId ProductId { get; private set; }

    /// <summary>Nombre del producto al momento de hacer el pedido (snapshot).</summary>
    public string ProductName { get; private set; }

    /// <summary>Cantidad de unidades pedidas.</summary>
    public int Quantity { get; private set; }

    /// <summary>Precio unitario al momento del pedido (snapshot inmutable).</summary>
    public Money UnitPrice { get; private set; }

    // Constructor interno/privado: solo Order puede crear OrderItems
    internal OrderItem(Guid id, ProductId productId, string productName, int quantity, Money unitPrice)
        : base(id)
    {
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    /// <summary>
    /// Calcula el subtotal de este ítem (precio x cantidad).
    /// Es lógica de dominio que vive en la entidad.
    /// </summary>
    public Money Subtotal => UnitPrice.Multiply(Quantity);

    /// <summary>
    /// Actualiza la cantidad del ítem.
    /// En DDD, los métodos tienen nombres de negocio, no "setters".
    /// </summary>
    internal void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        Quantity = newQuantity;
    }
}
