using ChallengeSnoop.Models.Entities;
using ChallengeSnoop.DataAccess.Repositories;
using Google.Apis.Auth;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ChallengeSnoop.Helpers.Configuration;

namespace ChallengeSnoop.Logic;

public interface IAuthenticationService
{
    Task<string> ValidateGoogleTokenAsync(string googleToken);
    string GenerateJwtToken(User user);
    bool ValidateJwtToken(string token, out ClaimsPrincipal? principal);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IGameStatisticRepository _statisticRepository;
    private readonly JwtSettings _jwtSettings;
    private readonly GoogleOAuthSettings _googleSettings;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IUserRepository userRepository,
        IGameStatisticRepository statisticRepository,
        JwtSettings jwtSettings,
        GoogleOAuthSettings googleSettings,
        ILogger<AuthenticationService> logger)
    {
        _userRepository = userRepository;
        _statisticRepository = statisticRepository;
        _jwtSettings = jwtSettings;
        _googleSettings = googleSettings;
        _logger = logger;
    }

    public async Task<string> ValidateGoogleTokenAsync(string googleToken)
    {
        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new[] { _googleSettings.ClientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(googleToken, settings);

            var existingUser = await _userRepository.GetByEmailAsync(payload.Email);

            User user;
            if (existingUser == null)
            {
                user = new User
                {
                    Email = payload.Email,
                    Username = payload.Name ?? payload.Email.Split('@')[0],
                    AvatarUrl = payload.Picture
                };

                user = await _userRepository.CreateAsync(user);

                var statistic = new GameStatistic
                {
                    UserId = user.Id,
                    Wins = 0,
                    Losses = 0,
                    Draws = 0
                };

                await _statisticRepository.CreateAsync(statistic);

                _logger.LogInformation($"New user created: {user.Email}");
            }
            else
            {
                user = existingUser;
            }

            return GenerateJwtToken(user);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Google token validation failed: {ex.Message}");
            throw new InvalidOperationException("Invalid Google token");
        }
    }

    public string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public bool ValidateJwtToken(string token, out ClaimsPrincipal? principal)
    {
        principal = null;
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

            principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
