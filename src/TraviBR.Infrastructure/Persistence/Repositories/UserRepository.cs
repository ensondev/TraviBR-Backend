using Microsoft.EntityFrameworkCore;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;
using TraviBR.Infrastructure.Persistence.Context;

namespace TraviBR.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TraviDbContext _context;

    public UserRepository(TraviDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(
                u => u.Email == email,
                cancellationToken
            );
    }

    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(
    string email,
    CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                u => u.Email == email,
                cancellationToken
            );
    }
}