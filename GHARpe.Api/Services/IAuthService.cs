using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;

namespace GHARpe.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<UserInfo?> GetUserInfoAsync(string token);
    Task<bool> ValidateTokenAsync(string token);
    string GenerateJwtToken(User user);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    
    // User Management
    Task<List<UserInfo>> GetAllUsersAsync();
    Task<List<UserInfo>> GetRecentUsersAsync(int count = 5);
    Task<bool> CreateUserAsync(UserForm userForm);
    Task<bool> UpdateUserAsync(int userId, UserForm userForm);
    Task<bool> DeleteUserAsync(int userId);
    Task<bool> ToggleUserStatusAsync(int userId);
    Task<bool> ChangeCurrentUserPasswordAsync(int userId, ChangePasswordRequest request);
    Task<bool> ChangeUserPasswordAsync(int userId, string newPassword);
    Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordRequest request);
}