
using Microsoft.EntityFrameworkCore;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;
using TraviBR.Infrastructure.Persistence.Context;


namespace TraviBR.Infrastructure.Persistence.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly TraviDbContext _context;

    public CompanyRepository(TraviDbContext context)
    {
        _context = context;
    }

    public async Task<Company> CreateWithAdministratorAsync(
        Company company,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // Buscar el rol Administrator.
            var administratorRoleId = await _context.Roles
                .Where(r => r.Name == "Administrator")
                .Select(r => r.IdRole)
                .SingleOrDefaultAsync(cancellationToken);

            if (administratorRoleId == 0)
            {
                throw new InvalidOperationException(
                    "No se encontró el rol Administrator.");
            }

            // Registrar la empresa.
            await _context.Companies.AddAsync(
                company,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            // Asociar al usuario con la empresa como Administrator.
            var companyUser = new CompanyUser
            {
                IdUser = userId,
                IdCompany = company.IdCompany,
                IdRole = administratorRoleId
            };

            await _context.CompanyUsers.AddAsync(
                companyUser,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            // Confirmar ambas operaciones.
            await transaction.CommitAsync(cancellationToken);

            return company;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Company?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.CompanyUsers
            .Where(cu => cu.IdUser == userId)
            .Select(cu => cu.Company!)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> IsAdministratorAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.CompanyUsers
            .AnyAsync(
                cu => cu.IdUser == userId &&
                    cu.Role!.Name == "Administrator",
                cancellationToken);
    }

    public async Task<Company> UpdateAsync(
        Company company,
        CancellationToken cancellationToken = default)
    {
        _context.Companies.Update(company);

        await _context.SaveChangesAsync(cancellationToken);

        return company;
    }

}
