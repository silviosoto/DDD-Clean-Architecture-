// =============================================================================
// CONCEPTO DDD: APPLICATION LAYER - DTOs y Commands
// =============================================================================
// La capa de Aplicación orquesta el flujo de trabajo para casos de uso.
//
// COMMANDS: Representan la INTENCIÓN de hacer algo (cambiar estado).
//   - PlaceOrderCommand: "Quiero crear un pedido"
//   - AddOrderItemCommand: "Quiero agregar un ítem al pedido"
//   - CancelOrderCommand: "Quiero cancelar el pedido"
//
// DTOs (Data Transfer Objects): Representan los datos que van y vienen de la API.
//   - Son objetos planos sin lógica de negocio.
//   - OrderResponse: Lo que devolvemos al cliente HTTP.
//
// Lo que hace Application Layer:
//   1. Recibe Commands/Queries del exterior (API, tests, etc.)
//   2. Coordina el Dominio (llama métodos del Aggregate)
//   3. Usa el Repository para persistir o recuperar datos
//   4. Publica los Domain Events recolectados
//   5. NO contiene lógica de negocio (eso va en el Dominio)
// =============================================================================

namespace DDD.OrderManagement.Application.DTOs;

// =============================================================================
// COMMANDS: Intenciones del cliente
// =============================================================================

/// <summary>
/// Command para crear un nuevo pedido.
/// Contiene todos los datos necesarios para la operación.
/// </summary>
public record PlaceOrderCommand(
    Guid CustomerId,
    string Street,
    string City,
    string Country,
    string ZipCode,
    string? Notes,
    List<OrderItemRequest> Items
);

/// <summary>
/// Command para confirmar un pedido existente.
/// </summary>
public record ConfirmOrderCommand(Guid OrderId);

/// <summary>
/// Command para cancelar un pedido.
/// </summary>
public record CancelOrderCommand(Guid OrderId, string Reason);

/// <summary>
/// Command para marcar un pedido como enviado.
/// </summary>
public record ShipOrderCommand(Guid OrderId, string TrackingNumber);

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
// DTOs de RESPUESTA: Lo que devolvemos al cliente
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
