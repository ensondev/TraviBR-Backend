using TraviBR.Domain.Entities;

namespace TraviBR.Application.Interfaces;

public interface ICompanyRepository
{
    Task<Company> CreateWithAdministratorAsync(
        Company company,
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<Company?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> IsAdministratorAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<Company> UpdateAsync(
        Company company,
        CancellationToken cancellationToken = default
    );
}