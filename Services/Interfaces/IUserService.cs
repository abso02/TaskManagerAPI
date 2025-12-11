using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Services.Interfaces
{
    public interface IUserService
    {

        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<UserDto?> GetByIdAsync(int id);
    }
}
