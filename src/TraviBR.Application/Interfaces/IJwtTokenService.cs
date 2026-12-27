using TraviBR.Domain.Entities;

namespace TraviBR.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}