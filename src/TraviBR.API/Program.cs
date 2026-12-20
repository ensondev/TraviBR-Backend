using TraviBR.Infrastructure;
using Microsoft.EntityFrameworkCore;
using TraviBR.Infrastructure.Persistence.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

//PRUEBA TEMPORAL DE CONEXION A POSTGRESQL
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<TraviDbContext>();

    try
    {
        await db.Database.OpenConnectionAsync();

        Console.WriteLine("CONEXION A POSTGRESQL EXITOSA");

        await db.Database.CloseConnectionAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine("ERROR DE CONEXION A POSTGRESQL:");
        Console.WriteLine(ex.ToString());
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
