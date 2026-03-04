using Repository.Infrastructure;
using Repository.Interfaces;
using Repository.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- Servicios ---
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Inyección de dependencias del repositorio
builder.Services.AddSingleton<IDapperHelper, DapperHelper>();
builder.Services.AddScoped<INumeroRepository, NumeroRepository>();

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Numeros API";
        options.Theme = ScalarTheme.BluePlanet;
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
