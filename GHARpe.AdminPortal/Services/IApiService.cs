using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;

namespace GHARpe.AdminPortal.Services;

public interface IApiService
{
    // Authentication
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<UserInfo?> GetCurrentUserAsync();
    
    // Job Listings
    Task<JobListingResponseDto?> GetJobListingsAsync(JobFilterDto filter);
    Task<JobDetailDto?> GetJobDetailAsync(int jobId);
    Task<List<JobStatusDto>?> GetJobStatusesAsync();
    Task<List<CategoryOptionDto>?> GetJobCategoriesAsync();
    Task<bool> DeleteJobAsync(int jobId);
    Task<bool> UpdateJobAsync(int jobId, UpdateJobDto updateJobDto);
    
    // Settings
    Task<bool> PurgeJobsDataAsync();
    
    // User Management
    Task<List<UserInfo>?> GetUsersAsync();
    Task<List<UserInfo>?> GetRecentUsersAsync(int count = 5);
    Task<bool> CreateUserAsync(UserForm userForm);
    Task<bool> UpdateUserAsync(int userId, UserForm userForm);
    Task<bool> DeleteUserAsync(int userId);
    Task<bool> ToggleUserStatusAsync(int userId);
    Task<bool> ChangeUserPasswordAsync(int userId, string newPassword);
    Task<(bool Success, string Message)> ChangePasswordAsync(ChangePasswordRequest request);
    Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordRequest request);
    
    // Category Management
    Task<CategoryListResponse?> GetCategoriesAsync();
    Task<CategoryListResponse?> GetParentCategoriesAsync();
    Task<CategoryResponse?> CreateCategoryAsync(CreateCategoryRequest request);
    Task<CategoryResponse?> UpdateCategoryAsync(UpdateCategoryRequest request);
    Task<(bool Success, string Message)> DeleteCategoryAsync(int categoryId);
    
    // API Logs
    Task<ApiLogListResponseDto?> GetApiLogsAsync(ApiLogFilterDto filter);
    Task<ApiLogDto?> GetApiLogAsync(int logId);
    Task<bool> DeleteApiLogAsync(int logId);
    Task<bool> ClearApiLogsAsync(int? olderThanDays = null);
    
    // Scheduling Methods
    Task<T?> GetAsync<T>(string endpoint, object? parameters = null);
    Task<T?> PostAsync<T>(string endpoint, object data);
    Task<T?> PutAsync<T>(string endpoint, object data);
    Task<bool> DeleteAsync(string endpoint);
}