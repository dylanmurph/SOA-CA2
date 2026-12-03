using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SOA_CA2.Api.Services.Auth;
using SOA_CA2.Shared.DTOs.Auth;

namespace SOA_CA2.Api.Controllers;

[Route("api/v1/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: api/v1/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDTO>> Register(RegisterDTO dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (result == null)
        {
            return Conflict("Email or gamertag is already in use.");
        }

        return StatusCode(StatusCodes.Status201Created, result);
    }

    // POST: api/v1/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDTO>> Login(LoginDTO dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result == null)
        {
            return Unauthorized("Invalid email or password.");
        }

        return Ok(result);
    }

    // GET: api/v1/auth/me
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            PlayerId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Gamertag = User.Identity?.Name,
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }
}