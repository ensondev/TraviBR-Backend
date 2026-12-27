
using TraviBR.Domain.Entities;

namespace TraviBR.Application.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default
    );

    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );
}
