
using TraviBR.Application.Features.Authentication.DTOs;
using TraviBR.Application.Features.Authentication.Services;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;

namespace TraviBR.Tests.Authentication;

public class AuthenticationServiceTests
{
    [Fact]
    public async Task RegisterAsync_ShouldRegisterUser_WhenEmailDoesNotExist()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var passwordService = new FakePasswordHashService();

        var service = new RegisterUserService(repository, passwordService);

        var request = new RegisterRequest
        {
            Name = "Andres",
            LastName = "Mendoza",
            Phone = "0998765432",
            Country = "Ecuador",
            City = "Guayaquil",
            Email = " ANDRES.MENDOZA@EXAMPLE.COM ",
            Password = "TraviTest2026!"
        };

        // Act
        bool result = await service.RegisterAsync(request);

        // Assert
        Assert.True(result);
        Assert.NotNull(repository.SavedUser);
        Assert.Equal("andres.mendoza@example.com", repository.SavedUser.Email);
        Assert.Equal("Andres", repository.SavedUser.Name);
        Assert.Equal("HASH_GENERADO", repository.SavedUser.PasswordHash);
        Assert.True(passwordService.HashWasCalled);
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnFalse_WhenEmailAlreadyExists()
    {
        // Arrange
        var repository = new FakeUserRepository
        {
            EmailExists = true
        };

        var passwordService = new FakePasswordHashService();

        var service = new RegisterUserService(repository, passwordService);

        var request = new RegisterRequest
        {
            Name = "Andres",
            LastName = "Mendoza",
            Phone = "0998765432",
            Country = "Ecuador",
            City = "Guayaquil",
            Email = "andres@example.com",
            Password = "TraviTest2026!"
        };

        // Act
        bool result = await service.RegisterAsync(request);

        // Assert
        Assert.False(result);
        Assert.Null(repository.SavedUser);
        Assert.False(passwordService.HashWasCalled);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnUser_WhenCredentialsAreCorrect()
    {
        // Arrange
        var user = new User
        {
            IdUser = Guid.NewGuid(),
            Name = "Andres",
            LastName = "Mendoza",
            Email = "andres@example.com",
            PasswordHash = "HASH_VALIDO"
        };

        var repository = new FakeUserRepository
        {
            ExistingUser = user
        };

        var passwordService = new FakePasswordHashService();

        var service = new LoginUserService(repository, passwordService);

        var request = new LoginRequest
        {
            Email = " ANDRES@EXAMPLE.COM ",
            Password = "TraviTest2026!"
        };

        // Act
        User? result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.IdUser, result.IdUser);
        Assert.Equal("andres@example.com", repository.LastSearchedEmail);
        Assert.True(passwordService.VerifyWasCalled);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var passwordService = new FakePasswordHashService();

        var service = new LoginUserService(repository, passwordService);

        var request = new LoginRequest
        {
            Email = "inexistente@example.com",
            Password = "TraviTest2026!"
        };

        // Act
        User? result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
        Assert.False(passwordService.VerifyWasCalled);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenPasswordIsIncorrect()
    {
        // Arrange
        var user = new User
        {
            IdUser = Guid.NewGuid(),
            Email = "andres@example.com",
            PasswordHash = "HASH_VALIDO"
        };

        var repository = new FakeUserRepository
        {
            ExistingUser = user
        };

        var passwordService = new FakePasswordHashService
        {
            IsPasswordValid = false
        };

        var service = new LoginUserService(repository, passwordService);

        var request = new LoginRequest
        {
            Email = "andres@example.com",
            Password = "ContraseñaIncorrecta"
        };

        // Act
        User? result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
        Assert.True(passwordService.VerifyWasCalled);
    }

    // Implementaciones falsas para aislar las pruebas de los servicios.

    private class FakeUserRepository : IUserRepository
    {
        public bool EmailExists { get; set; }

        public User? ExistingUser { get; set; }

        public User? SavedUser { get; private set; }

        public string? LastSearchedEmail { get; private set; }

        public Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            LastSearchedEmail = email;
            return Task.FromResult(EmailExists);
        }

        public Task AddAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            SavedUser = user;
            return Task.CompletedTask;
        }

        public Task<User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            LastSearchedEmail = email;
            return Task.FromResult(ExistingUser);
        }
    }

    private class FakePasswordHashService : IPasswordHashService
    {
        public bool HashWasCalled { get; private set; }

        public bool VerifyWasCalled { get; private set; }

        public bool IsPasswordValid { get; set; } = true;

        public string HashPassword(User user, string password)
        {
            HashWasCalled = true;
            return "HASH_GENERADO";
        }

        public bool VerifyPassword(
            User user,
            string passwordHash,
            string password)
        {
            VerifyWasCalled = true;
            return IsPasswordValid;
        }
    }
}
