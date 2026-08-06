using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReWear.API.Services;

namespace ReWear.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(
        AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("employee-login")]
    public async Task<IActionResult> EmployeeLogin(
        LoginRequestDto request)
    {
        var result =
            await _authService.LoginEmployee(
                request);

        if (result is null)
        {
            return Unauthorized(
                new
                {
                    message =
                        "Invalid credentials"
                });
        }

        return Ok(result);
    }

    [HttpPost("client-login")]
    public async Task<IActionResult> ClientLogin(
        LoginRequestDto request)
    {
        var result =
            await _authService.LoginClient(
                request);

        if (result is null)
        {
            return Unauthorized(
                new
                {
                    message =
                        "Invalid credentials"
                });
        }

        return Ok(result);
    }


    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            Name = User.FindFirst(ClaimTypes.Name)?.Value,
            Apellido = User.FindFirst(ClaimTypes.Surname)?.Value,
            Email = User.FindFirst(ClaimTypes.Email)?.Value,
            Role = User.FindFirst(ClaimTypes.Role)?.Value
        });
    }

    [Authorize]
    [HttpGet("employee-me")]
    public IActionResult EmployeeMe()
    {
        return Ok(new
        {
            EmployeeId =
                User.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value,

            Name =
                User.FindFirst(
                    ClaimTypes.Name)?.Value,

            Email =
                User.FindFirst(
                    ClaimTypes.Email)?.Value,

            Role =
                User.FindFirst(
                    ClaimTypes.Role)?.Value
        });
    }
}


