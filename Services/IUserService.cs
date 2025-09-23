using BreakThroughAPI.Models;
using BreakThroughAPI.Models.DTOs;

namespace BreakThroughAPI.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterUserAsync(UserRegistrationDto registrationDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(string userId);
        Task<bool> EmailExistsAsync(string email);
        bool VerifyPassword(string password, string hash);
    }
}