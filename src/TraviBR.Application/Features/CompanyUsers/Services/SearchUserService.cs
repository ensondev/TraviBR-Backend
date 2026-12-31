using TraviBR.Application.Features.CompanyUsers.DTOs;
using TraviBR.Application.Interfaces;

namespace TraviBR.Application.Features.CompanyUsers.Services;

public class SearchUserService
{
    private readonly ICompanyUserRepository _repository;

    public SearchUserService(ICompanyUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<SearchUserResponse?> ExecuteAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException(
                "El correo electrónico es obligatorio.");
        }

        string normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await _repository.GetUserByEmailAsync(
            normalizedEmail,
            cancellationToken);

        if (user is null)
        {
            return null;
        }

        bool isAssociated = await _repository.UserHasCompanyAsync(
            user.IdUser,
            cancellationToken);

        return new SearchUserResponse
        {
            IdUser = user.IdUser,
            Name = user.Name,
            LastName = user.LastName,
            Email = user.Email,
            IsAssociated = isAssociated
        };
    }
}