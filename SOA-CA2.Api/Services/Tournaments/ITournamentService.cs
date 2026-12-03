using SOA_CA2.Shared.DTOs.Tournaments;

namespace SOA_CA2.Api.Services.Tournaments
{
    public interface ITournamentService
    {
        Task<List<TournamentDTO>> GetAllAsync();
        Task<TournamentDTO?> GetByIdAsync(int id);
        Task<TournamentDTO?> CreateAsync(CreateTournamentDTO dto);
        Task<bool> UpdateAsync(int id, UpdateTournamentDTO dto);
    }
}