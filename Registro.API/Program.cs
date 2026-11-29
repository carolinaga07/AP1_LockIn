using Microsoft.EntityFrameworkCore;
using Registro.API.Data;
using Registro.API.Endpoints;
using Registro.API.Security;
using Registro.API.Services;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

// Directorio para almacenar SQLite
string rutaBase;

var azureHome = Environment.GetEnvironmentVariable("HOME");

if (!string.IsNullOrWhiteSpace(azureHome))
{
    // Almacenamiento persistente de Azure App Service
    rutaBase = Path.Combine(
        azureHome,
        "data",
        "RegistroAPI",
        "Database");
}
else
{
    // Desarrollo en Visual Studio
    rutaBase = Path.Combine(
        builder.Environment.ContentRootPath,
        "Database");
}

Directory.CreateDirectory(rutaBase);

var rutaDb = Path.Combine(rutaBase, "registro.db");

builder.Services.AddDbContext<RegistroDbContext>(options =>
    options.UseSqlite($"Data Source={rutaDb}"));
// Servicios
builder.Services.AddScoped<
    IPenalizacionesService,
    PenalizacionesService>();

// Documentación OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<RegistroDbContext>();

    await context.Database.MigrateAsync();
}

// Documentación solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Seguridad
app.UseMiddleware<ApiKeyMiddleware>();

// Endpoints
app.MapPenalizacionesEndpoints();

app.Run();