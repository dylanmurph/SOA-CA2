using Moq;
using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Tournaments;
using SOA_CA2.Api.Services.Tournaments;
using SOA_CA2.Shared.DTOs.Tournaments;

namespace SOA_CA2.Test.Services
{
    public class TournamentServiceTests
    {
        private readonly Mock<ITournamentRepository> _repo = new();
        private readonly TournamentService _service;

        public TournamentServiceTests()
        {
            _service = new TournamentService(_repo.Object);
        }

        private static Tournament SampleTournament()
        {
            return new Tournament
            {
                Id = 1,
                Name = "Test Tournament 1",
                MaxParticipants = 16,
                OrganiserId = 5,
                Game = new Game { Title = "Test Game 1" },
                Organiser = new Player { Id = 5, Gamertag = "DylanTest 1" }
            };
        }

        [Fact]
        public async Task GetAll_ReturnsTournaments()
        {
            _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Tournament> { SampleTournament() });

            var result = await _service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Test Tournament 1", result[0].Name);
        }

        [Fact]
        public async Task GetById_ReturnsTournamentDto()
        {
            _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(SampleTournament());

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Test Game 1", result!.GameTitle);
            Assert.Equal("DylanTest 1", result.OrganiserGamertag);
        }

        [Fact]
        public async Task Create_WhenValid_AddsTournament()
        {
            _repo.Setup(r => r.GameExistsAsync(1)).ReturnsAsync(true);
            _repo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(SampleTournament());

            var result = await _service.CreateAsync(
                new CreateTournamentDTO { Name = "Test Tournament 1", MaxParticipants = 16, GameId = 1 },
                organiserId: 5);

            Assert.NotNull(result);
            _repo.Verify(r => r.AddAsync(It.IsAny<Tournament>()), Times.Once);
        }

        [Fact]
        public async Task Update_ByOrganiser_UpdatesTournament()
        {
            var tournament = SampleTournament();
            _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

            var result = await _service.UpdateAsync(1, new UpdateTournamentDTO { Name = "Test Tournament 1 New", MaxParticipants = 8 }, playerId: 5, isAdmin: false);

            Assert.Equal(TournamentUpdateResult.Updated, result);
            Assert.Equal("Test Tournament 1 New", tournament.Name);
            _repo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}