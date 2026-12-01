using System.ComponentModel.DataAnnotations;

namespace SOA_CA2.Shared.Dtos.Tournaments
{
    public class UpdateTournamentDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        [Range(2, 128)]
        public int MaxParticipants { get; set; }

        [Required]
        public string Status { get; set; } = "Open";
    }
}