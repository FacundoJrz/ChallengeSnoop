using Microsoft.AspNetCore.Mvc;
using ChallengeSnoop.Models.DTOs;
using ChallengeSnoop.Logic;

namespace ChallengeSnoop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthenticationService _authService;

        // Inyectamos el servicio que contiene la lógica fuerte de validación
        public AuthController(AuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.Token))
            {
                return BadRequest("El token de Google es requerido.");
            }

            try
            {
                // Delegamos la validación en Google y la creación del usuario en BD
                var authResponse = await _authService.AuthenticateGoogleUserAsync(request.Token);
                return Ok(authResponse);
            }
            catch (Exception ex)
            {
                // Manejo de error simple para el Trainee
                return BadRequest(new { message = "Error al autenticar", details = ex.Message });
            }
        }
    }
}