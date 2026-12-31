using TraviBR.Application.Features.CompanyUsers.DTOs;
using TraviBR.Application.Interfaces;

namespace TraviBR.Application.Features.CompanyUsers.Services;

public class UpdateCompanyUserRoleService
{
    private readonly ICompanyUserRepository _repository;

    public UpdateCompanyUserRoleService(
        ICompanyUserRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        Guid userId,
        Guid companyId,
        UpdateCompanyUserRoleRequest request,
        Guid administratorUserId,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador del usuario no es válido.");
        }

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

        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new ArgumentException(
                "El nuevo rol es obligatorio.");
        }

        string roleName = request.RoleName.Trim();

        if (roleName.Equals(
            "Advisor",
            StringComparison.OrdinalIgnoreCase))
        {
            roleName = "Advisor";
        }
        else if (roleName.Equals(
            "Intern",
            StringComparison.OrdinalIgnoreCase))
        {
            roleName = "Intern";
        }
        else
        {
            throw new ArgumentException(
                "Solo se pueden asignar los roles Advisor e Intern.");
        }

        bool canManageCompany = await _repository.CanManageCompanyAsync(
            administratorUserId,
            companyId,
            cancellationToken);

        if (!canManageCompany)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para gestionar esta empresa.");
        }

        if (userId == administratorUserId)
        {
            throw new InvalidOperationException(
                "No puedes modificar tu propio rol.");
        }

        int? roleId = await _repository.GetRoleIdByNameAsync(
            roleName,
            cancellationToken);

        if (roleId is null)
        {
            throw new InvalidOperationException(
                "No se encontró el rol solicitado.");
        }

        await _repository.UpdateUserRoleAsync(
            userId,
            companyId,
            roleId.Value,
            cancellationToken);
    }
}