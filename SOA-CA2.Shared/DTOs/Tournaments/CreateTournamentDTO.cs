using System.ComponentModel.DataAnnotations;

namespace SOA_CA2.Shared.DTOs.Tournaments
{
    public class CreateTournamentDTO
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        [Range(2, 128)]
        public int MaxParticipants { get; set; }

        public int GameId { get; set; }

        public int OrganiserId { get; set; }
    }
}