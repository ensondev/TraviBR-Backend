using TraviBR.Application.Features.CompanyUsers.DTOs;
using TraviBR.Application.Interfaces;

namespace TraviBR.Application.Features.CompanyUsers.Services;

public class GetCompanyUsersService
{
    private readonly ICompanyUserRepository _repository;

    public GetCompanyUsersService(ICompanyUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CompanyUserResponse>> ExecuteAsync(
        Guid companyId,
        Guid administratorUserId,
        CancellationToken cancellationToken = default)
    {
        if (companyId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador de la empresa no es válido.");
        }

        if (administratorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador del Administrator no es válido.");
        }

        bool canManageCompany = await _repository.CanManageCompanyAsync(
            administratorUserId,
            companyId,
            cancellationToken);

        if (!canManageCompany)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para consultar los usuarios de esta empresa.");
        }

        return await _repository.GetCompanyUsersAsync(
            companyId,
            cancellationToken);
    }
}