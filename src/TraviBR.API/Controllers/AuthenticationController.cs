using Microsoft.AspNetCore.Mvc;
using TraviBR.Application.Features.Authentication.DTOs;
using TraviBR.Application.Features.Authentication.Services;
using TraviBR.Application.Interfaces;

namespace TraviBR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly RegisterUserService _registerUserService;
    private readonly LoginUserService _loginUserService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthenticationController(
        RegisterUserService registerUserService,
        LoginUserService loginUserService,
        IJwtTokenService jwtTokenService)
    {
        _registerUserService = registerUserService;
        _loginUserService = loginUserService;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        bool registered = await _registerUserService.RegisterAsync(
            request,
            cancellationToken
        );

        if (!registered)
        {
            return Conflict(new
            {
                message = "El correo electrónico ya está registrado."
            });
        }

        return Ok(new
        {
            message = "Usuario registrado correctamente."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _loginUserService.LoginAsync(
            request,
            cancellationToken
        );

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "Correo electrónico o contraseña incorrectos."
            });
        }

        string token = _jwtTokenService.GenerateToken(user);

        return Ok(new
        {
            message = "Inicio de sesión exitoso.",
            token,
            user = new
            {
                user.IdUser,
                user.Name,
                user.LastName,
                user.Email
            }
        });
    }
}