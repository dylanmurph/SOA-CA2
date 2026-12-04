using Microsoft.EntityFrameworkCore;
using SOA_CA2.Api.Models;

namespace SOA_CA2.Api.Repositories.Registrations
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Registration>> GetByTournamentAsync(int tournamentId)
        {
            return await _context.Registrations
                .Include(r => r.Player)
                .Include(r => r.Tournament)
                .Where(r => r.TournamentId == tournamentId)
                .OrderBy(r => r.RegisteredAt)
                .ToListAsync();
        }

        public async Task<List<Registration>> GetByPlayerAsync(int playerId)
        {
            return await _context.Registrations
                .Include(r => r.Player)
                .Include(r => r.Tournament)
                .Where(r => r.PlayerId == playerId)
                .OrderBy(r => r.Tournament.StartDate)
                .ToListAsync();
        }

        public async Task<Registration?> GetByIdAsync(int id)
        {
            return await _context.Registrations
                .Include(r => r.Player)
                .Include(r => r.Tournament)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> ExistsAsync(int tournamentId, int playerId)
        {
            return await _context.Registrations
                .AnyAsync(r => r.TournamentId == tournamentId && r.PlayerId == playerId);
        }

        public async Task AddAsync(Registration registration)
        {
            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Registration registration)
        {
            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
        }
    }
}