using Microsoft.AspNetCore.Identity;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;

namespace TraviBR.Infrastructure.Security;

public class PasswordHashService : IPasswordHashService
{
    private readonly PasswordHasher<User> _passwordHasher;

    public PasswordHashService()
    {
        _passwordHasher = new PasswordHasher<User>();
    }

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(
        User user,
        string passwordHash,
        string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            user,
            passwordHash,
            password
        );

        return result != PasswordVerificationResult.Failed;
    }
}
