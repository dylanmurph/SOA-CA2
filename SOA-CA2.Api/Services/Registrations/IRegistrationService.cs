using SOA_CA2.Shared.DTOs.Registrations;

namespace SOA_CA2.Api.Services.Registrations
{
    public interface IRegistrationService
    {
        Task<List<RegistrationDTO>> GetForTournamentAsync(int tournamentId);
        Task<List<RegistrationDTO>> GetForPlayerAsync(int playerId);
        Task<RegistrationDTO?> GetByIdAsync(int id);

        Task<(string? Error, RegistrationDTO? Registration)> JoinAsync(int tournamentId, int playerId);
        Task<string?> WithdrawAsync(int registrationId, int playerId, bool isAdmin);
    }
}