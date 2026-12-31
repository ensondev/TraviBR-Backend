
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TraviBR.Infrastructure.Persistence.Context;
using TraviBR.Application.Interfaces;
using TraviBR.Infrastructure.Security;
using TraviBR.Infrastructure.Persistence.Repositories;
using TraviBR.Application.Features.Authentication.Services;
using TraviBR.Application.Features.Companies.Services;
using TraviBR.Application.Features.CompanyUsers.Services;

namespace TraviBR.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TraviDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")
            )
        );

        services.AddScoped<IPasswordHashService, PasswordHashService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.AddScoped<RegisterUserService>();
        services.AddScoped<LoginUserService>();

        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<CreateCompanyService>();
        services.AddScoped<GetCompanyService>();
        services.AddScoped<UpdateCompanyService>();

        services.AddScoped<ICompanyUserRepository, CompanyUserRepository>();
        services.AddScoped<SearchUserService>();
        services.AddScoped<AssociateCompanyUserService>();
        services.AddScoped<GetCompanyUsersService>();
        services.AddScoped<UpdateCompanyUserRoleService>();

        return services;
    }
}
