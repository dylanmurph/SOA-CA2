using SOA_CA2.Shared.DTOs.Auth;

namespace SOA_CA2.Api.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto);
        Task<AuthResponseDTO?> LoginAsync(LoginDTO dto);
    }
}