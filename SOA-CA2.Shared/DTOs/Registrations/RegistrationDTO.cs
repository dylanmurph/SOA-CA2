namespace SOA_CA2.Shared.DTOs.Registrations
{
    public class RegistrationDTO
    {
        public int Id { get; set; }
        public int TournamentId { get; set; }
        public string TournamentName { get; set; } = string.Empty;
        public int PlayerId { get; set; }
        public string Gamertag { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
    }
}