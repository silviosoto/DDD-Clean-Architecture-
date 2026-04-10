// =============================================================================
// CONCEPTO DDD: DOMAIN EVENT HANDLER (Manejador de Eventos de Dominio)
// =============================================================================
// Los Event Handlers reaccionan a los Domain Events. Son el mecanismo de
// DESACOPLAMIENTO central de DDD.
//
// Ventaja del patrón:
//   - Order.Confirm() levanta OrderPlacedEvent
//   - NO sabe nada sobre qué pasa después (email, inventario, etc.)
//   - Los handlers se suscriben al evento y hacen su trabajo
//   - Puedes agregar nuevos handlers SIN modificar Order
//
// Este archivo define la interfaz que los handlers deben implementar.
// =============================================================================

using DDD.OrderManagement.Domain.Common;

namespace DDD.OrderManagement.Application.EventHandlers;

/// <summary>
/// Contrato genérico para todos los handlers de Domain Events.
/// TEvent: el tipo de evento que maneja este handler.
/// </summary>
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}
