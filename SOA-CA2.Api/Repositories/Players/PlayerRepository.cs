using Microsoft.EntityFrameworkCore;
using SOA_CA2.Api.Models;

namespace SOA_CA2.Api.Repositories.Players
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly AppDbContext _context;

        public PlayerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Player?> GetByEmailAsync(string email)
        {
            return await _context.Players.FirstOrDefaultAsync(p => p.Email == email);
        }

        public async Task<bool> EmailOrGamertagExistsAsync(string email, string gamertag)
        {
            return await _context.Players.AnyAsync(p => p.Email == email || p.Gamertag == gamertag);
        }

        public async Task AddAsync(Player player)
        {
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
        }
    }
}