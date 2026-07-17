using HosceDoctor_Appointment.Models.DTOs.Auth;
using HosceDoctor_Appointment.Models.Entities;

namespace HosceDoctor_Appointment.Services.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto> LoginAsync(LoginDto loginDto);
        Task<TokenResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<bool> LogoutAsync(int userId);
        Task<User> GetUserByIdAsync(int userId);
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
        Task<bool> ValidateTokenAsync(string token);
    }
}