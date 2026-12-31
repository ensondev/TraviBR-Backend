using System.ComponentModel.DataAnnotations;

namespace TraviBR.Application.Features.CompanyUsers.DTOs;

public class AssociateCompanyUserRequest
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La empresa es obligatoria.")]
    public Guid IdCompany { get; set; }

    [Required(ErrorMessage = "El rol es obligatorio.")]
    public string RoleName { get; set; } = string.Empty;
}