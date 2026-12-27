using TraviBR.Application.Features.Authentication.DTOs;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;

namespace TraviBR.Application.Features.Authentication.Services;

public class RegisterUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;

    public RegisterUserService(
        IUserRepository userRepository,
        IPasswordHashService passwordHashService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<bool> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        // Comprobar si el correo ya está registrado.
        bool emailExists = await _userRepository.ExistsByEmailAsync(
            email,
            cancellationToken
        );

        if (emailExists)
        {
            return false;
        }

        // Crear la entidad del usuario.
        var user = new User
        {
            Name = request.Name.Trim(),
            LastName = request.LastName.Trim(),
            Phone = request.Phone.Trim(),
            Country = request.Country.Trim(),
            City = request.City?.Trim(),
            Email = email
        };

        // Generar el hash de la contraseña.
        user.PasswordHash = _passwordHashService.HashPassword(
            user,
            request.Password
        );

        // Guardar el usuario.
        await _userRepository.AddAsync(user, cancellationToken);

        return true;
    }
}