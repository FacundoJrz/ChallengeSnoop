using ChallengeSnoop.Models.DTOs;
using ChallengeSnoop.DataAccess.Repositories;
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.Logic
{
    public class AuthenticationService
    {
        private readonly IUserRepository _userRepository;

        public AuthenticationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<AuthResponse> AuthenticateGoogleUserAsync(string googleToken)
        {
            // TODO: Aquí usarás Google.Apis.Auth para validar el token y obtener el email/nombre.
            // Esto es un mock para que tu aplicación compile.

            return new AuthResponse
            {
                Email = "email_prueba",
                Token = "jwt_temporal_para_que_compile",
                Username = "Jugador de Prueba"
            };
        }
    }
}