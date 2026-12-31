
using TraviBR.Application.Features.Companies.DTOs;
using TraviBR.Application.Interfaces;

namespace TraviBR.Application.Features.Companies.Services;

public class GetCompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public GetCompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<CompanyResponse?> ExecuteAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByUserIdAsync(
            userId,
            cancellationToken);

        if (company is null)
        {
            return null;
        }

        return new CompanyResponse
        {
            IdCompany = company.IdCompany,
            CompanyName = company.CompanyName,
            TaxId = company.TaxId,
            Country = company.Country,
            City = company.City,
            Address = company.Address,
            Description = company.Description,
            Status = company.Status,
            ParentCompanyId = company.ParentCompanyId
        };
    }
}
