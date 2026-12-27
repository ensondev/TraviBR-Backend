using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TraviBR.Infrastructure;
/* using Microsoft.EntityFrameworkCore;
using TraviBR.Infrastructure.Persistence.Context; */

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    string secretKey = builder.Configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("JWT Key no está configurada.");

    string issuer = builder.Configuration["Jwt:Issuer"]
        ?? throw new InvalidOperationException("JWT Issuer no está configurado.");

    string audience = builder.Configuration["Jwt:Audience"]
        ?? throw new InvalidOperationException("JWT Audience no está configurado.");

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = issuer,

        ValidateAudience = true,
        ValidAudience = audience,

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

//PRUEBA TEMPORAL DE CONEXION A POSTGRESQL
/* using (var scope = app.Services.CreateScope())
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
} */

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
