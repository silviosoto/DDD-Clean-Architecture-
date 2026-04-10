// =============================================================================
// INFRASTRUCTURE: DependencyInjection Extensions
// =============================================================================
// Este archivo registra todos los servicios de Infraestructura en el DI Container.
// Centraliza las configuraciones de infraestructura en un solo lugar.
//
// Patrón: Extension Method sobre IServiceCollection para organizar el registro.
// =============================================================================

using DDD.OrderManagement.Application.EventHandlers;
using DDD.OrderManagement.Application.Services;
using DDD.OrderManagement.Domain.Events;
using DDD.OrderManagement.Domain.Repositories;
using DDD.OrderManagement.Infrastructure.Persistence;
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
        // Registramos la implementación concreta para la interfaz del Dominio.
        // El Dominio solo conoce IOrderRepository; aquí conectamos la implementación.
        // Singleton: compartimos el mismo repositorio en memoria durante la vida de la app.
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // =====================================================================
        // DOMAIN EVENT HANDLERS
        // =====================================================================
        // Registramos todos los handlers de Domain Events.
        // Usamos arrays para que OrderService pueda recibir múltiples handlers.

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

        // Registramos los handlers concretos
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
