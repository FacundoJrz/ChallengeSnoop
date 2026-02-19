using ChallengeSnoop.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ChallengeSnoop.Logic;

namespace ChallengeSnoop.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IGameService _gameService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IGameService gameService, ILogger<ProfileController> logger)
    {
        _gameService = gameService;
        _logger = logger;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var stats = await _gameService.GetUserStatsAsync(userId);
            return Ok(stats);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError($"Error getting stats: {ex.Message}");
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Unexpected error: {ex.Message}");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }
}
