using PlantCare.DTOs;

namespace PlantCare.Services
{
    public interface IAuthService
    {

        Task<string> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
