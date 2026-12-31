using TraviBR.Domain.Entities;
using TraviBR.Application.Features.CompanyUsers.DTOs;

namespace TraviBR.Application.Interfaces;

public interface ICompanyUserRepository
{
    Task<User?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    Task<bool> UserHasCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> IsAdministratorAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> CanManageCompanyAsync(
        Guid administratorUserId,
        Guid targetCompanyId,
        CancellationToken cancellationToken = default
    );

    Task<int?> GetRoleIdByNameAsync(
        string roleName,
        CancellationToken cancellationToken = default
    );

    Task AssociateUserAsync(
        CompanyUser companyUser,
        CancellationToken cancellationToken = default
    );

    Task<List<CompanyUserResponse>> GetCompanyUsersAsync(
        Guid companyId,
        CancellationToken cancellationToken = default
    );

    Task UpdateUserRoleAsync(
        Guid userId,
        Guid companyId,
        int roleId,
        CancellationToken cancellationToken = default
    );
}