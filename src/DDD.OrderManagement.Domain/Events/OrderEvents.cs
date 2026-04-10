// =============================================================================
// DOMAIN EVENTS: Eventos específicos del Aggregate Order
// =============================================================================
// Estos eventos representan hechos del negocio que ocurrieron en el Aggregate.
// Son datos inmutables (records) que describen qué pasó.
//
// Convención de nombres: [NombreAggregate][AcciónEnPasado]Event
//   ✅ OrderPlacedEvent, OrderCancelledEvent, OrderShippedEvent
//   ❌ CreateOrder, OrderCreating, OnOrderCreate
// =============================================================================

using DDD.OrderManagement.Domain.Common;
using DDD.OrderManagement.Domain.ValueObjects;

namespace DDD.OrderManagement.Domain.Events;

/// <summary>
/// Evento: Un pedido fue creado exitosamente.
/// Se usa para: notificar al cliente, reservar inventario, etc.
/// </summary>
public record OrderPlacedEvent(
    OrderId OrderId,
    CustomerId CustomerId,
    Money TotalAmount
) : DomainEvent;

/// <summary>
/// Evento: Un pedido fue cancelado.
/// Se usa para: liberar inventario, notificar al cliente, procesar reembolso.
/// </summary>
public record OrderCancelledEvent(
    OrderId OrderId,
    string CancellationReason
) : DomainEvent;

/// <summary>
/// Evento: Un pedido fue marcado como enviado.
/// Se usa para: actualizar tracking, notificar al cliente, etc.
/// </summary>
public record OrderShippedEvent(
    OrderId OrderId,
    string TrackingNumber
) : DomainEvent;

/// <summary>
/// Evento: Se añadió un producto al pedido.
/// Se usa para: actualizar inventario reservado.
/// </summary>
public record OrderItemAddedEvent(
    OrderId OrderId,
    Guid ItemId,
    string ProductName,
    int Quantity
) : DomainEvent;
