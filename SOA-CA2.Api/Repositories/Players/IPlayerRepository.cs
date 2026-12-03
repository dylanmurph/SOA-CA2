using SOA_CA2.Api.Models;

namespace SOA_CA2.Api.Repositories.Players
{
    public interface IPlayerRepository
    {
        Task<Player?> GetByEmailAsync(string email);
        Task<bool> EmailOrGamertagExistsAsync(string email, string gamertag);
        Task AddAsync(Player player);
    }
}