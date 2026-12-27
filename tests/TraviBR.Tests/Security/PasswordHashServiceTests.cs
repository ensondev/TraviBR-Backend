
using TraviBR.Domain.Entities;
using TraviBR.Infrastructure.Security;

namespace TraviBR.Tests.Security;

public class PasswordHashServiceTests
{
    private readonly PasswordHashService _service = new();

    [Fact]
    public void HashPassword_ShouldGenerateHash()
    {
        // Arrange
        var user = new User();
        string password = "TraviBR123*";

        // Act
        string hash = _service.HashPassword(user, password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.NotEqual(password, hash);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_WhenPasswordIsCorrect()
    {
        // Arrange
        var user = new User();
        string password = "TraviBR123*";
        string hash = _service.HashPassword(user, password);

        // Act
        bool result = _service.VerifyPassword(user, hash, password);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_WhenPasswordIsIncorrect()
    {
        // Arrange
        var user = new User();
        string password = "TraviBR123*";
        string wrongPassword = "Incorrecta456*";

        string hash = _service.HashPassword(user, password);

        // Act
        bool result = _service.VerifyPassword(user, hash, wrongPassword);

        // Assert
        Assert.False(result);
    }
}
