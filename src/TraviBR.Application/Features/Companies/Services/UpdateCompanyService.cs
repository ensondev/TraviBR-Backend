using TraviBR.Application.Common.Exceptions;
using TraviBR.Application.Features.Companies.DTOs;
using TraviBR.Application.Interfaces;

namespace TraviBR.Application.Features.Companies.Services;

public class UpdateCompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public UpdateCompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<CompanyResponse> ExecuteAsync(
        UpdateCompanyRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador del usuario no es válido.");
        }

        // Obtener la empresa a la que pertenece el usuario.
        var company = await _companyRepository.GetByUserIdAsync(
            userId,
            cancellationToken);

        if (company is null)
        {
            throw new KeyNotFoundException(
                "El usuario no pertenece a ninguna empresa.");
        }

        // Verificar que el usuario sea Administrator.
        var isAdministrator = await _companyRepository.IsAdministratorAsync(
            userId,
            cancellationToken);

        if (!isAdministrator)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para modificar los datos de la empresa.");
        }

        // Actualizar únicamente los campos permitidos.
        company.CompanyName = request.CompanyName.Trim();
        company.Country = request.Country.Trim();
        company.City = request.City.Trim();
        company.Address = request.Address.Trim();
        company.Description = request.Description?.Trim();

        var updatedCompany = await _companyRepository.UpdateAsync(
            company,
            cancellationToken);

        return new CompanyResponse
        {
            IdCompany = updatedCompany.IdCompany,
            CompanyName = updatedCompany.CompanyName,
            TaxId = updatedCompany.TaxId,
            Country = updatedCompany.Country,
            City = updatedCompany.City,
            Address = updatedCompany.Address,
            Description = updatedCompany.Description,
            Status = updatedCompany.Status,
            ParentCompanyId = updatedCompany.ParentCompanyId
        };
    }
}