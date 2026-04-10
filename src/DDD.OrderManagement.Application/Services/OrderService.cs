// =============================================================================
// APPLICATION SERVICE: OrderService
// =============================================================================
// El Application Service es el ORQUESTADOR de los casos de uso.
// Es la capa de aplicación de DDD (no confundir con Domain Service).
//
// Responsabilidades:
//   1. Recibir los Commands/Queries del exterior (API, etc.)
//   2. Cargar el Aggregate desde el Repository
//   3. Llamar métodos del Aggregate (que contienen la lógica de negocio)
//   4. Persistir los cambios vía Repository
//   5. Despachar los Domain Events recolectados
//   6. Mapear el resultado a DTOs para devolver al exterior
//
// Lo que NO hace:
//   - NO contiene reglas de negocio (eso es del Dominio)
//   - NO sabe cómo se persisten los datos (eso es Infraestructura)
//   - NO sabe cómo se envía el email (eso es Infraestructura/Handler)
//
// Application Service vs Domain Service:
//   - ApplicationService: Orquesta, usa Repository, trabaja con DTOs
//   - DomainService: Contiene lógica de negocio que no cabe en una Entidad
// =============================================================================

using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.EventHandlers;
using DDD.OrderManagement.Domain.Aggregates;
using DDD.OrderManagement.Domain.Events;
using DDD.OrderManagement.Domain.Exceptions;
using DDD.OrderManagement.Domain.Repositories;
using DDD.OrderManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace DDD.OrderManagement.Application.Services;

/// <summary>
/// Servicio de Aplicación para la gestión de pedidos.
/// Orquesta los casos de uso relacionados con Order.
/// </summary>
public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<OrderService> _logger;

    // Inyectamos los handlers de eventos (en producción usaríamos MediatR o similar)
    private readonly IDomainEventHandler<OrderPlacedEvent>[] _orderPlacedHandlers;
    private readonly IDomainEventHandler<OrderCancelledEvent>[] _orderCancelledHandlers;
    private readonly IDomainEventHandler<OrderShippedEvent>[] _orderShippedHandlers;

    public OrderService(
        IOrderRepository orderRepository,
        ILogger<OrderService> logger,
        IDomainEventHandler<OrderPlacedEvent>[] orderPlacedHandlers,
        IDomainEventHandler<OrderCancelledEvent>[] orderCancelledHandlers,
        IDomainEventHandler<OrderShippedEvent>[] orderShippedHandlers)
    {
        _orderRepository = orderRepository;
        _logger = logger;
        _orderPlacedHandlers = orderPlacedHandlers;
        _orderCancelledHandlers = orderCancelledHandlers;
        _orderShippedHandlers = orderShippedHandlers;
    }

    // =========================================================================
    // CASO DE USO 1: Crear un nuevo pedido con sus ítems
    // =========================================================================
    /// <summary>
    /// Crea un nuevo pedido con los ítems especificados.
    /// Orquesta: validar → crear → agregar ítems → persistir → retornar DTO
    /// </summary>
    public async Task<OrderResponse> PlaceOrderAsync(
        PlaceOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creando nuevo pedido para cliente {CustomerId}", command.CustomerId);

        // 1. Construimos los Value Objects desde los datos crudos del Command
        var customerId = CustomerId.From(command.CustomerId);
        var deliveryAddress = Address.Create(command.Street, command.City, command.Country, command.ZipCode);

        // 2. Llamamos al Factory Method del Aggregate Root (lógica del Dominio)
        var order = Order.Create(customerId, deliveryAddress, command.Notes);

        // 3. Agregamos cada ítem al pedido (el Aggregate valida las invariantes)
        foreach (var item in command.Items)
        {
            var productId = ProductId.From(item.ProductId);
            var unitPrice = Money.Create(item.UnitPrice, item.Currency);
            order.AddItem(productId, item.ProductName, item.Quantity, unitPrice);
        }

        // 4. Persistimos el Aggregate a través del Repository
        await _orderRepository.AddAsync(order, cancellationToken);

        _logger.LogInformation("Pedido {OrderId} creado exitosamente", order.Id);

        // 5. Mapeamos el Aggregate a un DTO para devolver al exterior
        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 2: Confirmar un pedido
    // =========================================================================
    /// <summary>
    /// Confirma un pedido, disparando los Domain Events (email, inventario, etc.)
    /// </summary>
    public async Task<OrderResponse> ConfirmOrderAsync(
        ConfirmOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Cargamos el Aggregate desde el repositorio
        var orderId = OrderId.From(command.OrderId);
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
                    ?? throw new OrderNotFoundException(command.OrderId);

        // 2. Llamamos al método de dominio (el Aggregate valida sus invariantes)
        order.Confirm();

        // 3. Persistimos los cambios
        await _orderRepository.UpdateAsync(order, cancellationToken);

        // 4. Despachamos los Domain Events recolectados durante la operación
        await DispatchDomainEventsAsync(order, cancellationToken);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 3: Cancelar un pedido
    // =========================================================================
    public async Task<OrderResponse> CancelOrderAsync(
        CancelOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var orderId = OrderId.From(command.OrderId);
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
                    ?? throw new OrderNotFoundException(command.OrderId);

        // El Aggregate valida si se puede cancelar (no enviado, no entregado)
        order.Cancel(command.Reason);

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await DispatchDomainEventsAsync(order, cancellationToken);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 4: Enviar un pedido
    // =========================================================================
    public async Task<OrderResponse> ShipOrderAsync(
        ShipOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var orderId = OrderId.From(command.OrderId);
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
                    ?? throw new OrderNotFoundException(command.OrderId);

        order.Ship(command.TrackingNumber);

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await DispatchDomainEventsAsync(order, cancellationToken);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 5: Consultar pedido (Query)
    // =========================================================================
    public async Task<OrderResponse> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var id = OrderId.From(orderId);
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken)
                    ?? throw new OrderNotFoundException(orderId);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 6: Listar pedidos de un cliente
    // =========================================================================
    public async Task<IReadOnlyList<OrderResponse>> GetCustomerOrdersAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var id = CustomerId.From(customerId);
        var orders = await _orderRepository.GetByCustomerIdAsync(id, cancellationToken);
        return orders.Select(MapToResponse).ToList().AsReadOnly();
    }

    // =========================================================================
    // MÉTODOS PRIVADOS DE SOPORTE
    // =========================================================================

    /// <summary>
    /// Despacha los Domain Events recolectados en el Aggregate.
    /// En producción usaríamos MediatR, MassTransit, o similar.
    /// </summary>
    private async Task DispatchDomainEventsAsync(Order order, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in order.DomainEvents)
        {
            switch (domainEvent)
            {
                case OrderPlacedEvent placed:
                    foreach (var handler in _orderPlacedHandlers)
                        await handler.HandleAsync(placed, cancellationToken);
                    break;

                case OrderCancelledEvent cancelled:
                    foreach (var handler in _orderCancelledHandlers)
                        await handler.HandleAsync(cancelled, cancellationToken);
                    break;

                case OrderShippedEvent shipped:
                    foreach (var handler in _orderShippedHandlers)
                        await handler.HandleAsync(shipped, cancellationToken);
                    break;
            }
        }

        // Limpiamos los eventos después de procesarlos
        order.ClearDomainEvents();
    }

    /// <summary>
    /// Mapea el Aggregate Order a su DTO de respuesta.
    /// Este mapping vive en Application Layer, no en Domain ni Infrastructure.
    /// </summary>
    private static OrderResponse MapToResponse(Order order)
    {
        var items = order.Items.Select(item => new OrderItemResponse(
            Id: item.Id,
            ProductId: item.ProductId.Value,
            ProductName: item.ProductName,
            Quantity: item.Quantity,
            UnitPrice: item.UnitPrice.Amount,
            Subtotal: item.Subtotal.Amount,
            Currency: item.UnitPrice.Currency
        )).ToList();

        var total = order.CalculateTotal();

        return new OrderResponse(
            Id: order.Id.Value,
            CustomerId: order.CustomerId.Value,
            Status: order.Status.ToString(),
            DeliveryAddress: order.DeliveryAddress.ToString(),
            TotalAmount: total.Amount,
            Currency: total.Amount > 0 ? total.Currency : "COP",
            CreatedAt: order.CreatedAt,
            Items: items,
            Notes: order.Notes
        );
    }
}
