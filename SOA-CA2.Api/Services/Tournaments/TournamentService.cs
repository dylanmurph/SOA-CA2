using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Tournaments;
using SOA_CA2.Shared.DTOs.Tournaments;

namespace SOA_CA2.Api.Services.Tournaments
{
    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository _repository;

        public TournamentService(ITournamentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TournamentDTO>> GetAllAsync()
        {
            var tournaments = await _repository.GetAllAsync();
            return tournaments.Select(ToDTO).ToList();
        }

        public async Task<TournamentDTO?> GetByIdAsync(int id)
        {
            var tournament = await _repository.GetByIdAsync(id);
            return tournament == null ? null : ToDTO(tournament);
        }

        public async Task<TournamentDTO?> CreateAsync(CreateTournamentDTO dto, int organiserId)
        {
            if (!await _repository.GameExistsAsync(dto.GameId))
            {
                return null;
            }

            var tournament = new Tournament
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                MaxParticipants = dto.MaxParticipants,
                GameId = dto.GameId,
                OrganiserId = organiserId
            };

            await _repository.AddAsync(tournament);

            var created = await _repository.GetByIdAsync(tournament.Id);
            return ToDTO(created!);
        }

        public async Task<TournamentUpdateResult> UpdateAsync(int id, UpdateTournamentDTO dto, int playerId, bool isAdmin)
        {
            var tournament = await _repository.GetByIdAsync(id);
            if (tournament == null)
            {
                return TournamentUpdateResult.NotFound;
            }

            if (!isAdmin && tournament.OrganiserId != playerId)
            {
                return TournamentUpdateResult.Forbidden;
            }

            tournament.Name = dto.Name;
            tournament.Description = dto.Description;
            tournament.StartDate = dto.StartDate;
            tournament.MaxParticipants = dto.MaxParticipants;
            tournament.Status = dto.Status;

            await _repository.SaveChangesAsync();
            return TournamentUpdateResult.Updated;
        }

        private static TournamentDTO ToDTO(Tournament t)
        {
            return new TournamentDTO
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                StartDate = t.StartDate,
                MaxParticipants = t.MaxParticipants,
                Status = t.Status,
                GameId = t.GameId,
                GameTitle = t.Game.Title,
                OrganiserId = t.OrganiserId,
                OrganiserGamertag = t.Organiser.Gamertag,
                RegisteredCount = t.Registrations.Count,
                SpotsLeft = t.MaxParticipants - t.Registrations.Count
            };
        }
    }
}