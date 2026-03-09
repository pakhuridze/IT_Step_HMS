using HMS.Application.DTOs.Auth;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[Route("api/auth")] // ზუსტად ის ენდფოინთი რაც დავალებაშია
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var response = await _authService.RegisterAsync(dto);
        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        if (!response.Success)
            return Unauthorized(response);

        return Ok(response);
    }
}