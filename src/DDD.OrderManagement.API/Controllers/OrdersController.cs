// =============================================================================
// API: OrdersController (Refactorizado con MediatR)
// =============================================================================
// El Controller es la CAPA DE PRESENTACIÓN en DDD.
// Su único trabajo es:
//   1. Recibir datos HTTP (JSON del body, parámetros de URL, etc.)
//   2. Construir el Command/Query apropiado
//   3. Enviar al MediatR (que orquesta handlers, behaviors, validación, etc.)
//   4. Retornar la respuesta HTTP apropiada
//
// El controller NO tiene lógica de negocio.
// NO conoce el Dominio directamente (solo usa Commands y Queries).
// Desacoplamiento: MediatR maneja la orquestación.
// =============================================================================

using DDD.OrderManagement.Application.Commands.CancelOrder;
using DDD.OrderManagement.Application.Commands.ConfirmOrder;
using DDD.OrderManagement.Application.Commands.PlaceOrder;
using DDD.OrderManagement.Application.Commands.ShipOrder;
using DDD.OrderManagement.Application.DTOs;
using DDD.OrderManagement.Application.Queries.GetCustomerOrders;
using DDD.OrderManagement.Application.Queries.GetOrder;
using DDD.OrderManagement.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DDD.OrderManagement.API.Controllers;

/// <summary>
/// API REST para gestión de pedidos.
/// Usa MediatR para delegar a handlers, behaviors, validación y caché.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// POST /api/orders
    /// Crea un nuevo pedido usando PlaceOrderCommand.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderCommand command, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(command, ct);
            // 201 Created con la URL del recurso creado
            return CreatedAtAction(nameof(GetOrder), new { id = result.Id }, result);
        }
        catch (ValidationException ex)
        {
            // 400 Bad Request: validación fallida (FluentValidation)
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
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
    /// Obtiene un pedido por ID usando GetOrderQuery.
    /// Nota: Automáticamente cached por 5 minutos gracias a CachingBehavior.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        try
        {
            var query = new GetOrderQuery(id);
            var result = await _mediator.Send(query, ct);
            return Ok(result);
        }
        catch (OrderNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/orders/customer/{customerId}
    /// Obtiene todos los pedidos de un cliente usando GetCustomerOrdersQuery.
    /// Nota: Automáticamente cached por 5 minutos.
    /// </summary>
    [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetCustomerOrders(Guid customerId, CancellationToken ct)
    {
        var query = new GetCustomerOrdersQuery(customerId);
        var orders = await _mediator.Send(query, ct);
        return Ok(orders);
    }

    /// <summary>
    /// POST /api/orders/{id}/confirm
    /// Confirma un pedido usando ConfirmOrderCommand.
    /// </summary>
    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> ConfirmOrder(Guid id, CancellationToken ct)
    {
        try
        {
            var command = new ConfirmOrderCommand(id);
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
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
    /// Cancela un pedido usando CancelOrderCommand.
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
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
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
    /// Marca un pedido como enviado usando ShipOrderCommand.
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
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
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
