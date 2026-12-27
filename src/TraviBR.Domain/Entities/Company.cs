
namespace TraviBR.Domain.Entities;

public class Company
{
    public Guid IdCompany { get; set; }

    public Guid CreatedByUserId { get; set; }

    // Empresa principal a la que pertenece esta empresa.
    // Es null cuando se trata de una empresa principal.
    public Guid? ParentCompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string TaxId { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "Pending";

    // Usuario que creó la solicitud de empresa.
    public User? CreatedByUser { get; set; }

    // Relación con la empresa principal.
    public Company? ParentCompany { get; set; }

    // Franquicias pertenecientes a esta empresa.
    public ICollection<Company> Franchises { get; set; } = new List<Company>();
}
