// =============================================================================
// INFRASTRUCTURE: DependencyInjection Extensions
// =============================================================================
// Este archivo registra todos los servicios de Infraestructura en el DI Container.
// Centraliza las configuraciones de infraestructura en un solo lugar.
//
// Patrón: Extension Method sobre IServiceCollection para organizar el registro.
// =============================================================================

using DDD.OrderManagement.Application.Behaviors;
using DDD.OrderManagement.Application.EventHandlers;
using DDD.OrderManagement.Application.Services;
using DDD.OrderManagement.Domain.Events;
using DDD.OrderManagement.Domain.Repositories;
using DDD.OrderManagement.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DDD.OrderManagement.Infrastructure;

/// <summary>
/// Extensiones de configuración de la capa de Infraestructura.
/// Se llama desde Program.cs con: builder.Services.AddInfrastructure()
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // =====================================================================
        // REPOSITORIES
        // =====================================================================
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

        // =====================================================================
        // CACHING
        // =====================================================================
        services.AddMemoryCache();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // =====================================================================
        // MEDIATR: Registrar todos los handlers desde el assembly
        // =====================================================================
        services.AddMediatR(cfg =>
        {
            // Registra automáticamente todos los IRequestHandler y INotificationHandler
            // del assembly que contiene OrderService
            cfg.RegisterServicesFromAssembly(typeof(OrderService).Assembly);

            // Registrar Behaviors en orden de ejecución (pila)
            // Se ejecutan: Logging → Validación → Caching
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
        });

        // =====================================================================
        // FLUENTVALIDATION: Registrar validadores automáticamente
        // =====================================================================
        services.AddValidatorsFromAssembly(typeof(OrderService).Assembly);

        // =====================================================================
        // DOMAIN EVENT HANDLERS (Mantener patrón existente)
        // =====================================================================
        services.AddTransient<IDomainEventHandler<OrderPlacedEvent>[]>(sp =>
        [
            sp.GetRequiredService<SendOrderConfirmationEmailHandler>(),
            sp.GetRequiredService<ReserveInventoryHandler>()
        ]);

        services.AddTransient<IDomainEventHandler<OrderCancelledEvent>[]>(sp =>
        [
            sp.GetRequiredService<ReleaseInventoryOnCancelHandler>()
        ]);

        services.AddTransient<IDomainEventHandler<OrderShippedEvent>[]>(sp =>
        [
            sp.GetRequiredService<NotifyShipmentHandler>()
        ]);

        // Registrar los handlers concretos
        services.AddTransient<SendOrderConfirmationEmailHandler>();
        services.AddTransient<ReserveInventoryHandler>();
        services.AddTransient<ReleaseInventoryOnCancelHandler>();
        services.AddTransient<NotifyShipmentHandler>();

        // =====================================================================
        // APPLICATION SERVICES
        // =====================================================================
        services.AddTransient<OrderService>();

        return services;
    }
}
