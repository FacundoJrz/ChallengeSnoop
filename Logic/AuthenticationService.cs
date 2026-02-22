using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;
using ChallengeSnoop.Models.DTOs;
using ChallengeSnoop.DataAccess.Repositories;
using ChallengeSnoop.Models.Entities;

namespace ChallengeSnoop.Logic
{
    public class AuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration; // Necesario para leer el appsettings.json

        public AuthenticationService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<AuthResponse> AuthenticateGoogleUserAsync(string googleToken)
        {
            // 1. Validar el token con Google
            GoogleJsonWebSignature.Payload payload;
            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(googleToken);
            }
            catch (InvalidJwtException)
            {
                throw new Exception("El token de Google es inválido o ha expirado.");
            }

            // 2. Buscar si el usuario ya existe en nuestra base de datos
            var user = await _userRepository.GetByEmailAsync(payload.Email);

            //[cite_start]// 3. Si no existe, lo creamos y lo guardamos [cite: 14-15]
            if (user == null)
            {
                user = new User
                {
                    Email = payload.Email,
                    Name = payload.Name,
                    Username = payload.GivenName ?? payload.Name, // Username por defecto basado en su nombre
                    AvatarUrl = payload.Picture,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _userRepository.AddAsync(user);
            }

            // 4. Generar nuestro propio JWT para la sesión
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Name)
                }),
                Expires = DateTime.UtcNow.AddHours(24), // El token dura 24 horas
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtString = tokenHandler.WriteToken(token);

            // 5. Retornar la respuesta esperada por el frontend
            return new AuthResponse
            {
                Email = user.Email,
                Token = jwtString,
                Username = user.Username
            };
        }
    }
}