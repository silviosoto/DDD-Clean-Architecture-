// =============================================================================
// AGGREGATE ROOT: Order (Pedido)
// =============================================================================
// Order es el Aggregate Root de nuestro dominio. Encapsula:
//   - Su propio estado (OrderStatus)
//   - Sus entidades hijas (OrderItems)
//   - Las INVARIANTES (reglas de negocio que siempre deben cumplirse)
//   - Los Domain Events (qué pasó en el dominio)
//
// INVARIANTES de Order en este ejemplo:
//   1. Un pedido cancelado no puede modificarse
//   2. Un pedido enviado no puede cancelarse
//   3. No se pueden confirmar pedidos vacíos
//   4. Cada producto solo puede aparecer una vez (acumulamos la cantidad)
//
// FILOSOFÍA CLAVE:
//   El Aggregate "se defiende solo". Nunca podrá estar en un estado inválido
//   porque todas las modificaciones pasan por sus métodos que validan las reglas.
// =============================================================================

using DDD.OrderManagement.Domain.Common;
using DDD.OrderManagement.Domain.Entities;
using DDD.OrderManagement.Domain.Events;
using DDD.OrderManagement.Domain.Exceptions;
using DDD.OrderManagement.Domain.ValueObjects;

namespace DDD.OrderManagement.Domain.Aggregates;

/// <summary>
/// Posibles estados de un pedido. Definen qué operaciones son válidas.
/// </summary>
public enum OrderStatus
{
    /// <summary>El pedido fue creado pero no confirmado aún.</summary>
    Pending,

    /// <summary>El pedido fue confirmado y está siendo procesado.</summary>
    Processing,

    /// <summary>El pedido fue enviado al cliente.</summary>
    Shipped,

    /// <summary>El pedido fue entregado.</summary>
    Delivered,

    /// <summary>El pedido fue cancelado.</summary>
    Cancelled
}

/// <summary>
/// Aggregate Root: Order (Pedido).
///
/// Es el punto de entrada único para todas las operaciones del pedido.
/// Garantiza que el pedido siempre esté en un estado consistente.
/// </summary>
public class Order : AggregateRoot<OrderId>
{
    // =========================================================================
    // ESTADO PRIVADO del Aggregate
    // Solo expuesto de forma controlada a través de propiedades de solo lectura.
    // =========================================================================

    /// <summary>ID del cliente que realizó el pedido.</summary>
    public CustomerId CustomerId { get; private set; }

    /// <summary>Estado actual del pedido.</summary>
    public OrderStatus Status { get; private set; }

    /// <summary>Dirección de entrega del pedido.</summary>
    public Address DeliveryAddress { get; private set; }

    /// <summary>Fecha y hora en que se creó el pedido (UTC).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Notas opcionales para el pedido.</summary>
    public string? Notes { get; private set; }

    // Lista privada de ítems (solo Order puede modificarla)
    private readonly List<OrderItem> _items = new();

    /// <summary>
    /// Colección de ítems de solo lectura.
    /// El mundo exterior puede VER los ítems pero no modificarlos directamente.
    /// </summary>
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    // =========================================================================
    // CONSTRUCTOR PRIVADO
    // En DDD, ocultamos el constructor y usamos Factory Methods.
    // Así controlamos exactamente cómo se crean los Aggregates.
    // =========================================================================
    private Order(OrderId id, CustomerId customerId, Address deliveryAddress, string? notes)
        : base(id)
    {
        CustomerId = customerId;
        DeliveryAddress = deliveryAddress;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        Notes = notes;
    }

    // =========================================================================
    // FACTORY METHOD: Create
    // =========================================================================
    // El Factory Method reemplaza al constructor público. Beneficios:
    //   1. Nombre expresivo: Order.Create(...) es más claro que new Order(...)
    //   2. Validaciones centralizadas antes de crear el objeto
    //   3. Aquí levantamos el primer Domain Event: OrderPlacedEvent
    //   4. Podemos retornar Result<Order> en vez de lanzar excepción (opcional)
    // =========================================================================

    /// <summary>
    /// Crea un nuevo pedido validando las reglas de negocio iniciales.
    /// Este es el ÚNICO lugar donde se puede crear un Order nuevo.
    /// </summary>
    public static Order Create(CustomerId customerId, Address deliveryAddress, string? notes = null)
    {
        // Generamos un nuevo ID único para este pedido
        var orderId = OrderId.NewId();

        // Creamos el objeto (el constructor solo asigna valores)
        var order = new Order(orderId, customerId, deliveryAddress, notes);

        // El pedido no tiene ítems todavía, así que no levantamos OrderPlacedEvent aún.
        // El evento se levanta cuando se confirma el pedido (método Confirm).

        return order;
    }

    // =========================================================================
    // MÉTODOS DE DOMINIO (COMPORTAMIENTO)
    // =========================================================================
    // En DDD, los objetos del dominio tienen COMPORTAMIENTO, no solo datos.
    // Los métodos tienen nombres de NEGOCIO (Ubiquitous Language).
    //
    // Lo que NUNCA hacemos:
    //   order.Status = OrderStatus.Processing;  // ❌ No exponemos setters
    //
    // Lo que SÍ hacemos:
    //   order.Confirm();  // ✅ Método con nombre de negocio que valida reglas
    // =========================================================================

    /// <summary>
    /// Agrega un producto al pedido.
    /// Si el producto ya existe, incrementa la cantidad.
    /// </summary>
    public void AddItem(ProductId productId, string productName, int quantity, Money unitPrice)
    {
        // INVARIANTE: No se puede modificar un pedido cancelado o enviado
        EnsureOrderIsModifiable();

        if (quantity <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        // Buscamos si el producto ya está en el pedido (regla de negocio)
        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem is not null)
        {
            // Si ya existe: sumamos la cantidad al ítem existente
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            // Si no existe: creamos un nuevo OrderItem
            // Nota: El ID del item es un Guid simple (no un Value Object)
            var item = new OrderItem(Guid.NewGuid(), productId, productName, quantity, unitPrice);
            _items.Add(item);
        }

        // Levantamos el evento de dominio
        RaiseDomainEvent(new OrderItemAddedEvent(Id, Guid.NewGuid(), productName, quantity));
    }

    /// <summary>
    /// Confirma el pedido, pasando de Pending a Processing.
    /// Levanta el Domain Event principal: OrderPlacedEvent.
    /// </summary>
    public void Confirm()
    {
        // INVARIANTE: Solo se puede confirmar desde estado Pending
        if (Status != OrderStatus.Pending)
            throw new InvalidOrderStateException(Status.ToString(), "Confirmar");

        // INVARIANTE: No se puede confirmar un pedido vacío
        if (!_items.Any())
            throw new EmptyOrderException();

        Status = OrderStatus.Processing;

        // Levantamos el Domain Event principal de este Aggregate
        // Los handlers de este evento harán: enviar email, reservar inventario, etc.
        RaiseDomainEvent(new OrderPlacedEvent(Id, CustomerId, CalculateTotal()));
    }

    /// <summary>
    /// Registra el envío del pedido con un número de tracking.
    /// </summary>
    public void Ship(string trackingNumber)
    {
        // INVARIANTE: Solo se puede enviar desde estado Processing
        if (Status != OrderStatus.Processing)
            throw new InvalidOrderStateException(Status.ToString(), "Enviar");

        if (string.IsNullOrWhiteSpace(trackingNumber))
            throw new ArgumentException("El número de tracking es requerido.");

        Status = OrderStatus.Shipped;

        RaiseDomainEvent(new OrderShippedEvent(Id, trackingNumber));
    }

    /// <summary>
    /// Cancela el pedido con un motivo obligatorio.
    /// </summary>
    public void Cancel(string reason)
    {
        // INVARIANTE: Un pedido enviado o entregado no puede cancelarse
        if (Status is OrderStatus.Shipped or OrderStatus.Delivered)
            throw new InvalidOrderStateException(Status.ToString(), "Cancelar");

        if (Status == OrderStatus.Cancelled)
            throw new InvalidOrderStateException(Status.ToString(), "Cancelar");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("El motivo de cancelación es requerido.");

        Status = OrderStatus.Cancelled;
        _items.Clear(); // Al cancelar, limpiamos los ítems

        RaiseDomainEvent(new OrderCancelledEvent(Id, reason));
    }

    /// <summary>
    /// Actualiza la dirección de entrega (solo si el pedido aún está pendiente).
    /// </summary>
    public void UpdateDeliveryAddress(Address newAddress)
    {
        EnsureOrderIsModifiable();
        DeliveryAddress = newAddress;
    }

    // =========================================================================
    // MÉTODOS PRIVADOS DE DOMINIO
    // =========================================================================

    /// <summary>
    /// Calcula el total del pedido sumando todos los subtotales.
    /// Lógica de dominio pura: no depende de infraestructura.
    /// </summary>
    public Money CalculateTotal()
    {
        if (!_items.Any())
            return Money.ZeroCOP();

        // Fold/Reduce: acumulamos el total iterando los ítems
        var currency = _items.First().UnitPrice.Currency;
        var total = _items.Aggregate(
            Money.Create(0, currency),
            (acc, item) => acc.Add(item.Subtotal)
        );

        return total;
    }

    /// <summary>
    /// Verifica que el pedido se puede modificar.
    /// Centraliza la validación de estado para reutilizarla en múltiples métodos.
    /// </summary>
    private void EnsureOrderIsModifiable()
    {
        if (Status is OrderStatus.Cancelled or OrderStatus.Shipped or OrderStatus.Delivered)
            throw new InvalidOrderStateException(Status.ToString(), "Modificar");
    }
}
