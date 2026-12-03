using SOA_CA2.Shared.DTOs.Tournaments;

namespace SOA_CA2.Api.Services.Tournaments
{
    public interface ITournamentService
    {
        Task<List<TournamentDTO>> GetAllAsync();
        Task<TournamentDTO?> GetByIdAsync(int id);
        Task<TournamentDTO?> CreateAsync(CreateTournamentDTO dto, int organiserId);
        Task<TournamentUpdateResult> UpdateAsync(int id, UpdateTournamentDTO dto, int playerId, bool isAdmin);
    }
}