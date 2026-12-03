namespace SOA_CA2.Shared.DTOs.Auth
{
    public class AuthResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public int PlayerId { get; set; }
        public string Gamertag { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}