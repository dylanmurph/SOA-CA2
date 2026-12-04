using Moq;
using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Registrations;
using SOA_CA2.Api.Repositories.Tournaments;
using SOA_CA2.Api.Services.Registrations;
using SOA_CA2.Shared.Enums;

namespace SOA_CA2.Test.Services
{
    public class RegistrationServiceTests
    {
        private readonly Mock<IRegistrationRepository> _registrations = new();
        private readonly Mock<ITournamentRepository> _tournaments = new();
        private readonly RegistrationService _service;

        public RegistrationServiceTests()
        {
            _service = new RegistrationService(_registrations.Object, _tournaments.Object);
        }

        private static Tournament SampleTournament()
        {
            return new Tournament
            {
                Id = 1,
                Name = "Test Tournament 1",
                MaxParticipants = 16,
                StartDate = DateTime.UtcNow.AddDays(7),
                Status = TournamentStatus.Open,
                GameId = 1,
                Game = new Game { Id = 1, Title = "Test Game 1" },
                OrganiserId = 5,
                Organiser = new Player { Id = 5, Gamertag = "DylanTest 1" }
            };
        }

        private static Registration SampleRegistration()
        {
            return new Registration
            {
                Id = 1,
                TournamentId = 1,
                Tournament = SampleTournament(),
                PlayerId = 5,
                Player = new Player { Id = 5, Gamertag = "DylanTest 1" }
            };
        }

        [Fact]
        public async Task GetForTournament_ReturnsRegistrations()
        {
            _registrations.Setup(r => r.GetByTournamentAsync(1)).ReturnsAsync(new List<Registration> { SampleRegistration() });

            var result = await _service.GetForTournamentAsync(1);

            Assert.Single(result);
            Assert.Equal("DylanTest 1", result[0].Gamertag);
            Assert.Equal("Test Tournament 1", result[0].TournamentName);
        }

        [Fact]
        public async Task Join_WhenValid_AddsRegistration()
        {
            _tournaments.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(SampleTournament());
            _registrations.Setup(r => r.ExistsAsync(1, 5)).ReturnsAsync(false);
            _registrations.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(SampleRegistration());

            var (error, registration) = await _service.JoinAsync(1, playerId: 5);

            Assert.Null(error);
            Assert.NotNull(registration);
            Assert.Equal("DylanTest 1", registration!.Gamertag);
            _registrations.Verify(r => r.AddAsync(It.IsAny<Registration>()), Times.Once);
        }

        [Fact]
        public async Task Withdraw_OwnRegistration_RemovesIt()
        {
            var registration = SampleRegistration();
            _registrations.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(registration);

            var error = await _service.WithdrawAsync(1, playerId: 5, isAdmin: false);

            Assert.Null(error);
            _registrations.Verify(r => r.RemoveAsync(registration), Times.Once);
        }
    }
}