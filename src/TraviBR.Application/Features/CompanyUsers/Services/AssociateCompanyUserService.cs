using TraviBR.Application.Features.CompanyUsers.DTOs;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;

namespace TraviBR.Application.Features.CompanyUsers.Services;

public class AssociateCompanyUserService
{
    private readonly ICompanyUserRepository _repository;

    public AssociateCompanyUserService(
        ICompanyUserRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(
        AssociateCompanyUserRequest request,
        Guid administratorUserId,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException(
                "El correo electrónico es obligatorio.");
        }

        if (administratorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador del Administrator no es válido.");
        }

        if (request.IdCompany == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador de la empresa no es válido.");
        }

        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new ArgumentException(
                "El rol es obligatorio.");
        }

        string email = request.Email.Trim().ToLowerInvariant();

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
            request.IdCompany,
            cancellationToken);

        if (!canManageCompany)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para gestionar esta empresa.");
        }

        var user = await _repository.GetUserByEmailAsync(
            email,
            cancellationToken);

        if (user is null)
        {
            throw new KeyNotFoundException(
                "No existe un usuario registrado con ese correo electrónico.");
        }

        bool isAssociated = await _repository.UserHasCompanyAsync(
            user.IdUser,
            cancellationToken);

        if (isAssociated)
        {
            throw new InvalidOperationException(
                "El usuario ya pertenece a una empresa.");
        }

        int? roleId = await _repository.GetRoleIdByNameAsync(
            roleName,
            cancellationToken);

        if (roleId is null)
        {
            throw new InvalidOperationException(
                "No se encontró el rol solicitado.");
        }

        var companyUser = new CompanyUser
        {
            IdUser = user.IdUser,
            IdCompany = request.IdCompany,
            IdRole = roleId.Value
        };

        await _repository.AssociateUserAsync(
            companyUser,
            cancellationToken);
    }
}