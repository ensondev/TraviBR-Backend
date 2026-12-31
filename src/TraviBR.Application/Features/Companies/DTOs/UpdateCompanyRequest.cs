
using System.ComponentModel.DataAnnotations;

namespace TraviBR.Application.Features.Companies.DTOs;

public class UpdateCompanyRequest
{
    [Required]
    [MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}
