using TraviBR.Application.Features.Authentication.DTOs;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;

namespace TraviBR.Application.Features.Authentication.Services;

public class LoginUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;

    public LoginUserService(
        IUserRepository userRepository,
        IPasswordHashService passwordHashService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<User?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        // Buscar usuario por correo.
        User? user = await _userRepository.GetByEmailAsync(
            email,
            cancellationToken
        );

        if (user is null)
        {
            return null;
        }

        // Verificar contraseña.
        bool passwordIsValid = _passwordHashService.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        if (!passwordIsValid)
        {
            return null;
        }

        return user;
    }
}