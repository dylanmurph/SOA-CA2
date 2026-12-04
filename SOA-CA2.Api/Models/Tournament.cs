using SOA_CA2.Shared.Enums;

namespace SOA_CA2.Api.Models
{
    public class Tournament
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public int MaxParticipants { get; set; }
        public TournamentStatus Status { get; set; } = TournamentStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int GameId { get; set; }
        public Game Game { get; set; } = null!;

        public int OrganiserId { get; set; }
        public Player Organiser { get; set; } = null!;

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}