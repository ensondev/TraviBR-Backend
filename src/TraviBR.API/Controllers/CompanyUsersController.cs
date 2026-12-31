
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TraviBR.Application.Features.CompanyUsers.Services;
using TraviBR.Application.Features.CompanyUsers.DTOs;
using TraviBR.Application.Interfaces;

namespace TraviBR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompanyUsersController : ControllerBase
{
    private readonly SearchUserService _searchUserService;
    private readonly ICompanyUserRepository _repository;
    private readonly AssociateCompanyUserService _associateCompanyUserService;
    private readonly GetCompanyUsersService _getCompanyUsersService;
    private readonly UpdateCompanyUserRoleService _updateCompanyUserRoleService;

    public CompanyUsersController(
        SearchUserService searchUserService,
        ICompanyUserRepository repository,
        AssociateCompanyUserService associateCompanyUserService,
        GetCompanyUsersService getCompanyUsersService,
        UpdateCompanyUserRoleService updateCompanyUserRoleService)
    {
        _searchUserService = searchUserService;
        _repository = repository;
        _associateCompanyUserService = associateCompanyUserService;
        _getCompanyUsersService = getCompanyUsersService;
        _updateCompanyUserRoleService = updateCompanyUserRoleService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchUser(
        [FromQuery] string email,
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

        bool isAdministrator = await _repository.IsAdministratorAsync(
            userId,
            cancellationToken);

        if (!isAdministrator)
        {
            return Forbid();
        }

        try
        {
            var user = await _searchUserService.ExecuteAsync(
                email,
                cancellationToken);

            if (user is null)
            {
                return NotFound(new
                {
                    message = "No existe un usuario registrado con ese correo electrónico."
                });
            }

            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("associate")]
    public async Task<IActionResult> AssociateUser(
        [FromBody] AssociateCompanyUserRequest request,
        CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out Guid administratorUserId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        try
        {
            await _associateCompanyUserService.ExecuteAsync(
                request,
                administratorUserId,
                cancellationToken);

            return Ok(new
            {
                message = "Usuario asociado a la empresa correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetCompanyUsers(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out Guid administratorUserId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        try
        {
            var users = await _getCompanyUsersService.ExecuteAsync(
                companyId,
                administratorUserId,
                cancellationToken);

            return Ok(users);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPut("company/{companyId}/user/{userId}/role")]
    public async Task<IActionResult> UpdateUserRole(
        Guid companyId,
        Guid userId,
        [FromBody] UpdateCompanyUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        string? userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out Guid administratorUserId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        try
        {
            await _updateCompanyUserRoleService.ExecuteAsync(
                userId,
                companyId,
                request,
                administratorUserId,
                cancellationToken);

            return Ok(new
            {
                message = "Rol del usuario actualizado correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }
}