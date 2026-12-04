using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Players;
using SOA_CA2.Shared.DTOs.Auth;
using SOA_CA2.Shared.Enums;

namespace SOA_CA2.Api.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IPlayerRepository _players;
        private readonly IConfiguration _config;

        public AuthService(IPlayerRepository players, IConfiguration config)
        {
            _players = players;
            _config = config;
        }

        public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto)
        {
            if (await _players.EmailOrGamertagExistsAsync(dto.Email, dto.Gamertag))
            {
                return null;
            }

            var player = new Player
            {
                Gamertag = dto.Gamertag,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = PlayerRole.Player
            };

            await _players.AddAsync(player);
            return CreateToken(player);
        }

        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO dto)
        {
            var player = await _players.GetByEmailAsync(dto.Email);
            if (player == null || !BCrypt.Net.BCrypt.Verify(dto.Password, player.PasswordHash))
            {
                return null;
            }

            return CreateToken(player);
        }

        private AuthResponseDTO CreateToken(Player player)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, player.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, player.Id.ToString()),
                new Claim(ClaimTypes.Name, player.Gamertag),
                new Claim(ClaimTypes.Role, player.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddHours(2);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            return new AuthResponseDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expires,
                PlayerId = player.Id,
                Gamertag = player.Gamertag,
                Role = player.Role
            };
        }
    }
}