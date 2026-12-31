namespace TraviBR.Application.Features.CompanyUsers.DTOs;

public class SearchUserResponse
{
    public Guid IdUser { get; set; }

    public string Name { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsAssociated { get; set; }
}