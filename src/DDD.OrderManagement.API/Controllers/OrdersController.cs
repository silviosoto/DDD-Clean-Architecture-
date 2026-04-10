// =============================================================================
// API: OrdersController
// =============================================================================
// El Controller es la CAPA DE PRESENTACIÓN en DDD.
// Su único trabajo es:
//   1. Recibir datos HTTP (JSON del body, parámetros de URL, etc.)
//   2. Construir el Command apropiado
//   3. Llamar al Application Service
//   4. Retornar la respuesta HTTP apropiada
//
// El controller NO tiene lógica de negocio.
// NO conoce el Dominio directamente (solo usa Application Layer).
// =============================================================================

using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Services;
using DDD.OrderManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace DDD.OrderManagement.API.Controllers;

/// <summary>
/// API REST para gestión de pedidos.
/// Delega toda la lógica al OrderService de la capa de Aplicación.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(OrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    /// <summary>
    /// POST /api/orders
    /// Crea un nuevo pedido.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderCommand command, CancellationToken ct)
    {
        try
        {
            var result = await _orderService.PlaceOrderAsync(command, ct);
            // 201 Created con la URL del recurso creado
            return CreatedAtAction(nameof(GetOrder), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            // 400 Bad Request: datos inválidos de negocio
            return BadRequest(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            // 422 Unprocessable Entity: violación de regla de negocio
            return UnprocessableEntity(new { error = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/orders/{id}
    /// Obtiene un pedido por ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _orderService.GetOrderAsync(id, ct);
            return Ok(result);
        }
        catch (OrderNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/orders/customer/{customerId}
    /// Obtiene todos los pedidos de un cliente.
    /// </summary>
    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetCustomerOrders(Guid customerId, CancellationToken ct)
    {
        var orders = await _orderService.GetCustomerOrdersAsync(customerId, ct);
        return Ok(orders);
    }

    /// <summary>
    /// POST /api/orders/{id}/confirm
    /// Confirma un pedido (cambia estado a Processing).
    /// </summary>
    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> ConfirmOrder(Guid id, CancellationToken ct)
    {
        try
        {
            var command = new ConfirmOrderCommand(id);
            var result = await _orderService.ConfirmOrderAsync(command, ct);
            return Ok(result);
        }
        catch (OrderNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            return UnprocessableEntity(new { error = ex.Message });
        }
    }

    /// <summary>
    /// POST /api/orders/{id}/cancel
    /// Cancela un pedido con un motivo.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(
        Guid id,
        [FromBody] CancelOrderRequest request,
        CancellationToken ct)
    {
        try
        {
            var command = new CancelOrderCommand(id, request.Reason);
            var result = await _orderService.CancelOrderAsync(command, ct);
            return Ok(result);
        }
        catch (OrderNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            return UnprocessableEntity(new { error = ex.Message });
        }
    }

    /// <summary>
    /// POST /api/orders/{id}/ship
    /// Marca un pedido como enviado con número de tracking.
    /// </summary>
    [HttpPost("{id:guid}/ship")]
    public async Task<IActionResult> ShipOrder(
        Guid id,
        [FromBody] ShipOrderRequest request,
        CancellationToken ct)
    {
        try
        {
            var command = new ShipOrderCommand(id, request.TrackingNumber);
            var result = await _orderService.ShipOrderAsync(command, ct);
            return Ok(result);
        }
        catch (OrderNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            return UnprocessableEntity(new { error = ex.Message });
        }
    }
}

// Request bodies simples para los endpoints de acción
public record CancelOrderRequest(string Reason);
public record ShipOrderRequest(string TrackingNumber);
