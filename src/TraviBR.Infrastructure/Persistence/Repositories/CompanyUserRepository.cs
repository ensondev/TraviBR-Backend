using Microsoft.EntityFrameworkCore;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;
using TraviBR.Infrastructure.Persistence.Context;
using Npgsql;
using TraviBR.Application.Features.CompanyUsers.DTOs;

namespace TraviBR.Infrastructure.Persistence.Repositories;

public class CompanyUserRepository : ICompanyUserRepository
{
    private readonly TraviDbContext _context;

    public CompanyUserRepository(TraviDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.Users
            .FirstOrDefaultAsync(
                u => u.Email == normalizedEmail,
                cancellationToken);
    }

    public async Task<bool> UserHasCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.CompanyUsers
            .AnyAsync(
                cu => cu.IdUser == userId,
                cancellationToken);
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

    public async Task<bool> CanManageCompanyAsync(
        Guid administratorUserId,
        Guid targetCompanyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.CompanyUsers
            .AnyAsync(
                cu => cu.IdUser == administratorUserId &&
                    cu.Role!.Name == "Administrator" &&
                    (
                        cu.IdCompany == targetCompanyId ||
                        (
                            cu.Company!.ParentCompanyId == null &&
                            _context.Companies.Any(c =>
                                c.IdCompany == targetCompanyId &&
                                c.ParentCompanyId == cu.IdCompany)
                        )
                    ),
                cancellationToken);
    }

    public async Task<int?> GetRoleIdByNameAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .Where(r => r.Name == roleName)
            .Select(r => (int?)r.IdRole)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AssociateUserAsync(
        CompanyUser companyUser,
        CancellationToken cancellationToken = default)
    {
        await _context.CompanyUsers.AddAsync(
            companyUser,
            cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException postgresException &&
                postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new InvalidOperationException(
                "El usuario ya está asociado a una empresa.",
                ex);
        }
    }

    public async Task<List<CompanyUserResponse>> GetCompanyUsersAsync(
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await _context.CompanyUsers
            .Where(cu => cu.IdCompany == companyId)
            .Select(cu => new CompanyUserResponse
            {
                IdCompanyUser = cu.IdCompanyUser,
                IdUser = cu.IdUser,
                Name = cu.User!.Name,
                LastName = cu.User!.LastName,
                Email = cu.User!.Email,
                RoleName = cu.Role!.Name
            })
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateUserRoleAsync(
        Guid userId,
        Guid companyId,
        int roleId,
        CancellationToken cancellationToken = default)
    {
        var companyUser = await _context.CompanyUsers
            .FirstOrDefaultAsync(
                cu => cu.IdUser == userId &&
                    cu.IdCompany == companyId,
                cancellationToken);

        if (companyUser is null)
        {
            throw new KeyNotFoundException(
                "El usuario no pertenece a la empresa indicada.");
        }

        companyUser.IdRole = roleId;

        await _context.SaveChangesAsync(cancellationToken);
    }
}