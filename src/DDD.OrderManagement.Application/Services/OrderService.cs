// =============================================================================
// APPLICATION SERVICE: OrderService (Refactorizado para MediatR)
// =============================================================================
// El Application Service es el ORQUESTADOR de los casos de uso.
// Ahora recibe Commands/Queries desde los Handlers de MediatR.
//
// Responsabilidades:
//   1. Recibir los Commands/Queries del Handlers
//   2. Cargar el Aggregate desde el Repository
//   3. Llamar métodos del Aggregate (que contienen la lógica de negocio)
//   4. Persistir los cambios vía Repository
//   5. Despachar los Domain Events recolectados
//   6. Mapear el resultado a DTOs para devolver al exterior
//
// Lo que NO hace:
//   - NO contiene reglas de negocio (eso es del Dominio)
//   - NO sabe cómo se persisten los datos (eso es Infraestructura)
//   - NO maneja transacciones (los Behaviors lo harán si es necesario)
// =============================================================================

using DDD.OrderManagement.Application.Commands.CancelOrder;
using DDD.OrderManagement.Application.Commands.ConfirmOrder;
using DDD.OrderManagement.Application.Commands.PlaceOrder;
using DDD.OrderManagement.Application.Commands.ShipOrder;
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.EventHandlers;
using DDD.OrderManagement.Domain.Aggregates;
using DDD.OrderManagement.Domain.Events;
using DDD.OrderManagement.Domain.Exceptions;
using DDD.OrderManagement.Domain.Repositories;
using DDD.OrderManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using PlaceOrderCommandMediatR = DDD.OrderManagement.Application.Commands.PlaceOrder.PlaceOrderCommand;
using ConfirmOrderCommandMediatR = DDD.OrderManagement.Application.Commands.ConfirmOrder.ConfirmOrderCommand;
using CancelOrderCommandMediatR = DDD.OrderManagement.Application.Commands.CancelOrder.CancelOrderCommand;
using ShipOrderCommandMediatR = DDD.OrderManagement.Application.Commands.ShipOrder.ShipOrderCommand;

namespace DDD.OrderManagement.Application.Services;

/// <summary>
/// Servicio de Aplicación para la gestión de pedidos.
/// Orquesta los casos de uso relacionados con Order.
/// </summary>
public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<OrderService> _logger;

    // Inyectamos los handlers de eventos de dominio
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
    // CASO DE USO 1: Crear un nuevo pedido
    // =========================================================================
    public async Task<OrderResponse> PlaceOrderAsync(
        PlaceOrderCommandMediatR command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creando nuevo pedido para cliente {CustomerId}", command.CustomerId);

        var customerId = CustomerId.From(command.CustomerId);
        var deliveryAddress = Address.Create(command.Street, command.City, command.Country, command.ZipCode);

        var order = Order.Create(customerId, deliveryAddress, command.Notes);

        foreach (var item in command.Items)
        {
            var productId = ProductId.From(item.ProductId);
            var unitPrice = Money.Create(item.UnitPrice, item.Currency);
            order.AddItem(productId, item.ProductName, item.Quantity, unitPrice);
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        _logger.LogInformation("Pedido {OrderId} creado exitosamente", order.Id);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 2: Confirmar un pedido
    // =========================================================================
    public async Task<OrderResponse> ConfirmOrderAsync(
        ConfirmOrderCommandMediatR command,
        CancellationToken cancellationToken = default)
    {
        var orderId = OrderId.From(command.OrderId);
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
                    ?? throw new OrderNotFoundException(command.OrderId);

        order.Confirm();

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await DispatchDomainEventsAsync(order, cancellationToken);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 3: Cancelar un pedido
    // =========================================================================
    public async Task<OrderResponse> CancelOrderAsync(
        CancelOrderCommandMediatR command,
        CancellationToken cancellationToken = default)
    {
        var orderId = OrderId.From(command.OrderId);
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken)
                    ?? throw new OrderNotFoundException(command.OrderId);

        order.Cancel(command.Reason);

        await _orderRepository.UpdateAsync(order, cancellationToken);
        await DispatchDomainEventsAsync(order, cancellationToken);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 4: Enviar un pedido
    // =========================================================================
    public async Task<OrderResponse> ShipOrderAsync(
        ShipOrderCommandMediatR command,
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
    // CASO DE USO 5: Obtener un pedido por ID
    // =========================================================================
    public async Task<OrderResponse> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var id = OrderId.From(orderId);
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken)
                    ?? throw new OrderNotFoundException(orderId);

        return MapToResponse(order);
    }

    // =========================================================================
    // CASO DE USO 6: Obtener pedidos de un cliente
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

        order.ClearDomainEvents();
    }

    /// <summary>
    /// Mapea el Aggregate Order a su DTO de respuesta.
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
