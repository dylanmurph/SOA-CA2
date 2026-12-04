using SOA_CA2.Api.Models;

namespace SOA_CA2.Api.Repositories.Registrations
{
    public interface IRegistrationRepository
    {
        Task<List<Registration>> GetByTournamentAsync(int tournamentId);
        Task<List<Registration>> GetByPlayerAsync(int playerId);
        Task<Registration?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int tournamentId, int playerId);
        Task AddAsync(Registration registration);
        Task RemoveAsync(Registration registration);
    }
}