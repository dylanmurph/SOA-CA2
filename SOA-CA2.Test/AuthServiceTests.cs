using Microsoft.Extensions.Configuration;
using Moq;
using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Players;
using SOA_CA2.Api.Services.Auth;
using SOA_CA2.Shared.DTOs.Auth;

namespace SOA_CA2.Test.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IPlayerRepository> _players = new();
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "22a5e23b712f590b00d0819a0742d6efa3aba1d585f733327ddc1fe0487df6a6",
                    ["Jwt:Issuer"] = "test",
                    ["Jwt:Audience"] = "test"
                })
                .Build();

            _service = new AuthService(_players.Object, config);
        }

        private static Player SamplePlayer()
        {
            return new Player
            {
                Id = 5,
                Gamertag = "DylanTest 1",
                Email = "dylantest1@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!")
            };
        }

        [Fact]
        public async Task Register_WhenNew_CreatesPlayerWithHashedPassword()
        {
            _players.Setup(r => r.EmailOrGamertagExistsAsync("dylantest1@test.com", "DylanTest 1")).ReturnsAsync(false);

            var result = await _service.RegisterAsync(new RegisterDTO
            {
                Gamertag = "DylanTest 1",
                Email = "dylantest1@test.com",
                Password = "Password123!"
            });

            Assert.NotNull(result);
            Assert.Equal("DylanTest 1", result!.Gamertag);
            Assert.False(string.IsNullOrEmpty(result.Token));
            _players.Verify(r => r.AddAsync(It.Is<Player>(p => p.PasswordHash != "Password123!")), Times.Once);
        }

        [Fact]
        public async Task Login_WithCorrectPassword_ReturnsToken()
        {
            _players.Setup(r => r.GetByEmailAsync("dylantest1@test.com")).ReturnsAsync(SamplePlayer());

            var result = await _service.LoginAsync(new LoginDTO
            {
                Email = "dylantest1@test.com",
                Password = "Password123!"
            });

            Assert.NotNull(result);
            Assert.Equal("DylanTest 1", result!.Gamertag);
            Assert.False(string.IsNullOrEmpty(result.Token));
        }
    }
}