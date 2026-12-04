using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Registrations;
using SOA_CA2.Api.Repositories.Tournaments;
using SOA_CA2.Shared.DTOs.Registrations;
using SOA_CA2.Shared.Enums;

namespace SOA_CA2.Api.Services.Registrations
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _registrations;
        private readonly ITournamentRepository _tournaments;

        public RegistrationService(IRegistrationRepository registrations, ITournamentRepository tournaments)
        {
            _registrations = registrations;
            _tournaments = tournaments;
        }

        public async Task<List<RegistrationDTO>> GetForTournamentAsync(int tournamentId)
        {
            var registrations = await _registrations.GetByTournamentAsync(tournamentId);
            return registrations.Select(ToDTO).ToList();
        }

        public async Task<List<RegistrationDTO>> GetForPlayerAsync(int playerId)
        {
            var registrations = await _registrations.GetByPlayerAsync(playerId);
            return registrations.Select(ToDTO).ToList();
        }

        public async Task<RegistrationDTO?> GetByIdAsync(int id)
        {
            var registration = await _registrations.GetByIdAsync(id);
            return registration == null ? null : ToDTO(registration);
        }

        public async Task<(string? Error, RegistrationDTO? Registration)> JoinAsync(int tournamentId, int playerId)
        {
            var tournament = await _tournaments.GetByIdAsync(tournamentId);

            if (tournament == null)
                return ("Tournament not found.", null);

            if (tournament.Status != TournamentStatus.Open)
                return ("This tournament is not open for registration.", null);

            if (tournament.StartDate <= DateTime.UtcNow)
                return ("This tournament has already started.", null);

            if (await _registrations.ExistsAsync(tournamentId, playerId))
                return ("You are already registered for this tournament.", null);

            if (tournament.Registrations.Count >= tournament.MaxParticipants)
                return ("This tournament is full.", null);

            var registration = new Registration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _registrations.AddAsync(registration);

            var created = await _registrations.GetByIdAsync(registration.Id);
            return (null, ToDTO(created!));
        }

        public async Task<string?> WithdrawAsync(int registrationId, int playerId, bool isAdmin)
        {
            var registration = await _registrations.GetByIdAsync(registrationId);

            if (registration == null)
                return "Registration not found.";

            if (!isAdmin && registration.PlayerId != playerId)
                return "Forbidden";

            if (registration.Tournament.StartDate <= DateTime.UtcNow)
                return "You can't withdraw after the tournament has started.";

            await _registrations.RemoveAsync(registration);
            return null;
        }

        private static RegistrationDTO ToDTO(Registration r)
        {
            return new RegistrationDTO
            {
                Id = r.Id,
                TournamentId = r.TournamentId,
                TournamentName = r.Tournament.Name,
                PlayerId = r.PlayerId,
                Gamertag = r.Player.Gamertag,
                RegisteredAt = r.RegisteredAt
            };
        }
    }
}