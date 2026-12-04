using SOA_CA2.Shared.Enums;

namespace SOA_CA2.Api.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Gamertag { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public PlayerRole Role { get; set; } = PlayerRole.Player;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Tournament> OrganisedTournaments { get; set; } = new List<Tournament>();
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}