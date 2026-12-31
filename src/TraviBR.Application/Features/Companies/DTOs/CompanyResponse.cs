
namespace TraviBR.Application.Features.Companies.DTOs;

public class CompanyResponse
{
    public Guid IdCompany { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string TaxId { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = string.Empty;

    public Guid? ParentCompanyId { get; set; }
}
