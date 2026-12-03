using System.ComponentModel.DataAnnotations;

namespace SOA_CA2.Shared.DTOs.Auth
{
    public class RegisterDTO
    {
        [Required, StringLength(30, MinimumLength = 3)]
        public string Gamertag { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}