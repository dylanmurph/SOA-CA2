using Microsoft.EntityFrameworkCore;
using SOA_CA2.Api.Models;
using SOA_CA2.Api.Repositories.Tournaments;

namespace SOA_CA2.Api.Repositories
{
    public class TournamentRepository : ITournamentRepository
    {
        private readonly AppDbContext _context;

        public TournamentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _context.Tournaments
                .Include(t => t.Game)
                .Include(t => t.Organiser)
                .Include(t => t.Registrations)
                .OrderBy(t => t.StartDate)
                .ToListAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _context.Tournaments
                .Include(t => t.Game)
                .Include(t => t.Organiser)
                .Include(t => t.Registrations)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task AddAsync(Tournament tournament)
        {
            _context.Tournaments.Add(tournament);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> GameExistsAsync(int gameId)
        {
            return await _context.Games.AnyAsync(g => g.Id == gameId);
        }

        public async Task<bool> PlayerExistsAsync(int playerId)
        {
            return await _context.Players.AnyAsync(p => p.Id == playerId);
        }
    }
}