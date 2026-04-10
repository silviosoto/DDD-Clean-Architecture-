// =============================================================================
// EVENT HANDLERS: Implementaciones de handlers para eventos de Order
// =============================================================================
// Cada handler tiene UNA responsabilidad específica y responde a UN evento.
// Siguen el principio de responsabilidad única (SRP).
//
// En producción, estos handlers podrían:
//   - Enviar emails usando IEmailService
//   - Actualizar el inventario llamando a IInventoryService
//   - Publicar mensajes a un bus de mensajes (RabbitMQ, Azure Service Bus)
//
// En este ejemplo, usamos Console.WriteLine para que sea simple de entender.
// =============================================================================

using DDD.OrderManagement.Domain.Events;
using Microsoft.Extensions.Logging;

namespace DDD.OrderManagement.Application.EventHandlers;

/// <summary>
/// Handler: Cuando se confirma un pedido (OrderPlacedEvent).
/// Responsabilidad: Enviar notificación de confirmación al cliente.
/// </summary>
public class SendOrderConfirmationEmailHandler : IDomainEventHandler<OrderPlacedEvent>
{
    private readonly ILogger<SendOrderConfirmationEmailHandler> _logger;

    public SendOrderConfirmationEmailHandler(ILogger<SendOrderConfirmationEmailHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(OrderPlacedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        // En producción: llamaríamos a un IEmailService para enviar el email
        _logger.LogInformation(
            "📧 [EMAIL] Enviando confirmación para pedido {OrderId} al cliente {CustomerId}. Total: {Total}",
            domainEvent.OrderId,
            domainEvent.CustomerId,
            domainEvent.TotalAmount);

        // Simulamos trabajo asíncrono (en real: HttpClient, SMTP, etc.)
        await Task.Delay(10, cancellationToken);
    }
}

/// <summary>
/// Handler: Cuando se confirma un pedido (OrderPlacedEvent).
/// Responsabilidad: Reservar el inventario de los productos.
/// Nota: El MISMO evento puede tener MÚLTIPLES handlers.
/// </summary>
public class ReserveInventoryHandler : IDomainEventHandler<OrderPlacedEvent>
{
    private readonly ILogger<ReserveInventoryHandler> _logger;

    public ReserveInventoryHandler(ILogger<ReserveInventoryHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(OrderPlacedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        // En producción: llamaríamos a IInventoryService.ReserveAsync(...)
        _logger.LogInformation(
            "📦 [INVENTARIO] Reservando inventario para pedido {OrderId}",
            domainEvent.OrderId);

        await Task.Delay(10, cancellationToken);
    }
}

/// <summary>
/// Handler: Cuando se cancela un pedido (OrderCancelledEvent).
/// Responsabilidad: Liberar el inventario reservado.
/// </summary>
public class ReleaseInventoryOnCancelHandler : IDomainEventHandler<OrderCancelledEvent>
{
    private readonly ILogger<ReleaseInventoryOnCancelHandler> _logger;

    public ReleaseInventoryOnCancelHandler(ILogger<ReleaseInventoryOnCancelHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(OrderCancelledEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "♻️ [INVENTARIO] Liberando inventario del pedido cancelado {OrderId}. Motivo: {Reason}",
            domainEvent.OrderId,
            domainEvent.CancellationReason);

        await Task.Delay(10, cancellationToken);
    }
}

/// <summary>
/// Handler: Cuando se envía un pedido (OrderShippedEvent).
/// Responsabilidad: Notificar al cliente con el número de tracking.
/// </summary>
public class NotifyShipmentHandler : IDomainEventHandler<OrderShippedEvent>
{
    private readonly ILogger<NotifyShipmentHandler> _logger;

    public NotifyShipmentHandler(ILogger<NotifyShipmentHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(OrderShippedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "🚚 [ENVÍO] Pedido {OrderId} enviado. Tracking: {TrackingNumber}",
            domainEvent.OrderId,
            domainEvent.TrackingNumber);

        await Task.Delay(10, cancellationToken);
    }
}
