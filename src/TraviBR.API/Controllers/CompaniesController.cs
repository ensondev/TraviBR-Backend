
using TraviBR.Application.Common.Exceptions;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TraviBR.Application.Features.Companies.DTOs;
using TraviBR.Application.Features.Companies.Services;

namespace TraviBR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompaniesController : ControllerBase
{
    private readonly CreateCompanyService _createCompanyService;
    private readonly GetCompanyService _getCompanyService;
    private readonly UpdateCompanyService _updateCompanyService;

    public CompaniesController(
        CreateCompanyService createCompanyService,
        GetCompanyService getCompanyService,
        UpdateCompanyService updateCompanyService)
    {
        _createCompanyService = createCompanyService;
        _getCompanyService = getCompanyService;
        _updateCompanyService = updateCompanyService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out Guid userId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        try
        {
            var company = await _createCompanyService.ExecuteAsync(
                request,
                userId,
                cancellationToken);

            return Ok(new
            {
                message = "Empresa registrada correctamente. Está pendiente de aprobación.",
                company
            });
        }
        catch (CompanyAlreadyExistsException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyCompany(
        CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out Guid userId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        var company = await _getCompanyService.ExecuteAsync(
            userId,
            cancellationToken);

        if (company is null)
        {
            return NotFound(new
            {
                message = "El usuario no pertenece a ninguna empresa."
            });
        }

        return Ok(company);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyCompany(
        [FromBody] UpdateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out Guid userId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        try
        {
            var company = await _updateCompanyService.ExecuteAsync(
                request,
                userId,
                cancellationToken);

            return Ok(new
            {
                message = "Empresa actualizada correctamente.",
                company
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
