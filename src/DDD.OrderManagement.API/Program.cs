// =============================================================================
// Program.cs - Punto de entrada de la API
// =============================================================================
// Aquí configuramos:
//   1. Los servicios del Dependency Injection Container
//   2. El pipeline de middleware HTTP
//
// Los Extension Methods AddInfrastructure() y AddApplication() organizan
// el registro de servicios de cada capa.
// =============================================================================

using DDD.OrderManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// REGISTRO DE SERVICIOS (Dependency Injection)
// =====================================================================

// Registramos controladores
builder.Services.AddControllers();

// Registramos servicios de Infraestructura (repositories, etc.)
builder.Services.AddInfrastructure();

// Registramos servicios de Aplicación (application services, event handlers)
builder.Services.AddApplication();

// Swagger para documentación y pruebas
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "DDD Order Management API",
        Version = "v1",
        Description = "Ejemplo de Domain-Driven Design en .NET. " +
                      "Demuestra Aggregates, Value Objects, Domain Events y más."
    });
});

// =====================================================================
// MIDDLEWARE PIPELINE
// =====================================================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DDD Order Management v1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
