using ChallengeSnoop.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ChallengeSnoop.Logic;

namespace ChallengeSnoop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthenticationService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("google")]
    public async Task<IActionResult> AuthenticateWithGoogle([FromBody] GoogleTokenRequest request)
    {
        if (string.IsNullOrEmpty(request.Token))
        {
            return BadRequest(new { message = "Token is required" });
        }

        try
        {
            var jwtToken = await _authService.ValidateGoogleTokenAsync(request.Token);
            return Ok(new { token = jwtToken });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError($"Google authentication failed: {ex.Message}");
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Authentication error: {ex.Message}");
            return StatusCode(500, new { message = "Authentication failed" });
        }
    }
}
