namespace TraviBR.Application.Features.CompanyUsers.DTOs;

public class CompanyUserResponse
{
    public Guid IdCompanyUser { get; set; }
    public Guid IdUser { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
}