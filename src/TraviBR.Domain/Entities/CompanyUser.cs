
namespace TraviBR.Domain.Entities;

public class CompanyUser
{
    public Guid IdCompanyUser { get; set; }

    public Guid IdUser { get; set; }

    public Guid IdCompany { get; set; }

    public int IdRole { get; set; }

    // Relaciones de navegación.
    public User? User { get; set; }

    public Company? Company { get; set; }

    public Role? Role { get; set; }
}
