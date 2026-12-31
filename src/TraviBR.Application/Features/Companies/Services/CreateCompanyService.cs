using TraviBR.Application.Common.Exceptions;
using TraviBR.Application.Features.Companies.DTOs;
using TraviBR.Application.Interfaces;
using TraviBR.Domain.Entities;

namespace TraviBR.Application.Features.Companies.Services;

public class CreateCompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public CreateCompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<CompanyResponse> ExecuteAsync(
        CreateCompanyRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("El identificador del usuario no es válido.");
        }

        // Comprobar si el usuario ya pertenece a una empresa.
        var existingCompany = await _companyRepository.GetByUserIdAsync(
            userId,
            cancellationToken);

        if (existingCompany is not null)
        {
            throw new CompanyAlreadyExistsException();
        }

        var company = new Company
        {
            CreatedByUserId = userId,
            CompanyName = request.CompanyName.Trim(),
            TaxId = request.TaxId.Trim(),
            Country = request.Country.Trim(),
            City = request.City.Trim(),
            Address = request.Address.Trim(),
            Description = request.Description?.Trim(),
            Status = "Pending",
            ParentCompanyId = null
        };

        var createdCompany =
            await _companyRepository.CreateWithAdministratorAsync(
                company,
                userId,
                cancellationToken);

        return new CompanyResponse
        {
            IdCompany = createdCompany.IdCompany,
            CompanyName = createdCompany.CompanyName,
            TaxId = createdCompany.TaxId,
            Country = createdCompany.Country,
            City = createdCompany.City,
            Address = createdCompany.Address,
            Description = createdCompany.Description,
            Status = createdCompany.Status,
            ParentCompanyId = createdCompany.ParentCompanyId
        };
    }
}