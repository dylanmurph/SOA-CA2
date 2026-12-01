using SOA_CA2.Api.Models;

namespace SOA_CA2.Api.Repositories.Tournaments
{
    public interface ITournamentRepository
    {
        Task<List<Tournament>> GetAllAsync();
        Task<Tournament?> GetByIdAsync(int id);
        Task AddAsync(Tournament tournament);
        Task SaveChangesAsync();
        Task<bool> GameExistsAsync(int gameId);
        Task<bool> PlayerExistsAsync(int playerId);
    }
}