using System.ComponentModel.DataAnnotations;

namespace TraviBR.Application.Features.CompanyUsers.DTOs;

public class UpdateCompanyUserRoleRequest
{
    [Required(ErrorMessage = "El nuevo rol es obligatorio.")]
    public string RoleName { get; set; } = string.Empty;
}