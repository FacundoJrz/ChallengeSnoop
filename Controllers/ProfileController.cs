using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ChallengeSnoop.Logic;
using ChallengeSnoop.Models.DTOs;

namespace ChallengeSnoop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Impide el paso a quien no tenga un JWT válido
    public class ProfileController : ControllerBase
    {
        private readonly GameService _gameService;

        // Inyectamos el servicio que consulta los repositorios de BD
        public ProfileController(GameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<UserStatsResponse>> GetStats()
        {
            // Extraemos el ID del usuario directamente de los claims del token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(userIdClaim.Value);

            try
            {
                var stats = await _gameService.GetUserStatsAsync(userId);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener estadísticas", details = ex.Message });
            }
        }
    }
}