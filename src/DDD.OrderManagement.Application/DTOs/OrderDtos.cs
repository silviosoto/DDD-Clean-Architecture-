// =============================================================================
// APPLICATION LAYER: DTOs (Data Transfer Objects)
// =============================================================================
// DTOs para transferir datos entre capas.
//
// NOTA: Los Commands ahora están en folders específicos (Commands/, Queries/)
// implementados como MediatR Requests.
// Este archivo mantiene los Request DTOs y Response DTOs.
// =============================================================================

namespace DDD.OrderManagement.Application.DTOs;

// =============================================================================
// REQUEST DTOs: Datos de entrada desde la API
// =============================================================================

/// <summary>
/// Datos de un ítem al crear un pedido.
/// </summary>
public record OrderItemRequest(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency
);

// =============================================================================
// RESPONSE DTOs: Lo que devolvemos al cliente
// =============================================================================

/// <summary>
/// Respuesta con los datos de un pedido.
/// Versión "aplanada" del Aggregate para consumo externo.
/// </summary>
public record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string Status,
    string DeliveryAddress,
    decimal TotalAmount,
    string Currency,
    DateTime CreatedAt,
    List<OrderItemResponse> Items,
    string? Notes
);

/// <summary>
/// Respuesta con los datos de un ítem del pedido.
/// </summary>
public record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    string Currency
);
