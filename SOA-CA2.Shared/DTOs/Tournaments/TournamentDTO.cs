using SOA_CA2.Shared.Enums;

namespace SOA_CA2.Shared.DTOs.Tournaments
{
    public class TournamentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public int MaxParticipants { get; set; }
        public TournamentStatus Status { get; set; }
        public int GameId { get; set; }
        public string GameTitle { get; set; } = string.Empty;
        public int OrganiserId { get; set; }
        public string OrganiserGamertag { get; set; } = string.Empty;
        public int RegisteredCount { get; set; }
        public int SpotsLeft { get; set; }
    }
}