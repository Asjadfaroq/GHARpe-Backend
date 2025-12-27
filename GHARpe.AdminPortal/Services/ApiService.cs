using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;
using Microsoft.JSInterop;
using RestSharp;
using System.Text;
using System.Text.Json;

namespace GHARpe.AdminPortal.Services;

public class ApiService : IApiService
{
    private readonly RestClient _restClient;
    private readonly IJSRuntime _jsRuntime;
    private string? _jwtToken;

    public ApiService(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        var baseAddress = httpClient.BaseAddress?.ToString() ?? "http://localhost:5283/";
        Console.WriteLine($"🔗 API Service initialized with base address: {baseAddress}");
        var options = new RestClientOptions(baseAddress)
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        _restClient = new RestClient(options);
        _jsRuntime = jsRuntime;
    }

    private bool IsServerSide()
    {
        try
        {
            _jsRuntime.InvokeVoidAsync("console.log", "test");
            return false;
        }
        catch
        {
            return true;
        }
    }

    private async Task<string?> GetTokenAsync()
    {
        if (IsServerSide())
        {
            return null;
        }

        try
        {
            if (string.IsNullOrEmpty(_jwtToken))
            {
                _jwtToken = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
            }
            return _jwtToken;
        }
        catch
        {
            return null;
        }
    }

    private async Task<RestRequest> CreateAuthenticatedRequestAsync(string endpoint, Method method)
    {
        var request = new RestRequest(endpoint, method);
        
        var token = await GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            request.AddHeader("Authorization", $"Bearer {token}");
        }
        
        return request;
    }

    // Authentication Methods
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        if (IsServerSide())
        {
            Console.WriteLine("⚠️ Login called during SSR");
            return new AuthResponse { Success = false };
        }

        try
        {
            Console.WriteLine($"🌐 Making login request to API...");
            var restRequest = new RestRequest("api/auth/login", Method.Post).AddJsonBody(request);
            var response = await _restClient.ExecuteAsync<AuthResponse>(restRequest);
            
            Console.WriteLine($"📡 API Response Status: {response.StatusCode}");
            Console.WriteLine($"📡 API Response Content: {response.Content}");
            
            var authResponse = response.Data ?? new AuthResponse { Success = false };
            Console.WriteLine($"🔑 Auth Response: Success={authResponse.Success}, Token={!string.IsNullOrEmpty(authResponse.Token)}");
            
            if (authResponse.Success && !string.IsNullOrEmpty(authResponse.Token))
            {
                _jwtToken = authResponse.Token;
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", authResponse.Token);
                Console.WriteLine($"💾 Token saved to localStorage");
            }
            
            return authResponse;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 Login API error: {ex.Message}");
            return new AuthResponse { Success = false };
        }
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var restRequest = new RestRequest("api/auth/register", Method.Post).AddJsonBody(request);
        var response = await _restClient.ExecuteAsync<AuthResponse>(restRequest);
        return response.Data ?? new AuthResponse { Success = false };
    }

    public async Task<UserInfo?> GetCurrentUserAsync()
    {
        var request = await CreateAuthenticatedRequestAsync("api/auth/me", Method.Get);
        var response = await _restClient.ExecuteAsync<UserInfo>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    // Job Listings Methods
    public async Task<JobListingResponseDto?> GetJobListingsAsync(JobFilterDto filter)
    {
        var queryParams = new List<string>();
        
        if (filter.Page > 0) queryParams.Add($"page={filter.Page}");
        if (filter.PageSize > 0) queryParams.Add($"pageSize={filter.PageSize}");
        if (filter.DateFrom.HasValue) queryParams.Add($"dateFrom={filter.DateFrom:yyyy-MM-dd}");
        if (filter.DateTo.HasValue) queryParams.Add($"dateTo={filter.DateTo:yyyy-MM-dd}");
        if (!string.IsNullOrEmpty(filter.Search)) queryParams.Add($"search={Uri.EscapeDataString(filter.Search)}");

        if (!string.IsNullOrEmpty(filter.Categories)) queryParams.Add($"categories={Uri.EscapeDataString(filter.Categories)}");
        if (!string.IsNullOrEmpty(filter.Status)) queryParams.Add($"status={Uri.EscapeDataString(filter.Status)}");
        
        var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
        var request = await CreateAuthenticatedRequestAsync($"api/job{queryString}", Method.Get);
        var response = await _restClient.ExecuteAsync<JobListingResponseDto>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    public async Task<JobDetailDto?> GetJobDetailAsync(int jobId)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/job/{jobId}", Method.Get);
        var response = await _restClient.ExecuteAsync<JobDetailDto>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    public async Task<List<JobStatusDto>?> GetJobStatusesAsync()
    {
        var request = await CreateAuthenticatedRequestAsync("api/job/statuses", Method.Get);
        var response = await _restClient.ExecuteAsync<List<JobStatusDto>>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    public async Task<List<CategoryOptionDto>?> GetJobCategoriesAsync()
    {
        var request = await CreateAuthenticatedRequestAsync("api/job/categories", Method.Get);
        var response = await _restClient.ExecuteAsync<List<CategoryOptionDto>>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    public async Task<bool> DeleteJobAsync(int jobId)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/job/{jobId}", Method.Delete);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> UpdateJobAsync(int jobId, UpdateJobDto updateJobDto)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/job/{jobId}", Method.Put);
        request.AddJsonBody(updateJobDto);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    // Settings Methods
    public async Task<bool> PurgeJobsDataAsync()
    {
        var request = await CreateAuthenticatedRequestAsync("api/settings/purge-jobs-data", Method.Post);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }



    // User Management Methods
    public async Task<List<UserInfo>?> GetUsersAsync()
    {
        var request = await CreateAuthenticatedRequestAsync("api/users", Method.Get);
        var response = await _restClient.ExecuteAsync<List<UserInfo>>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    public async Task<List<UserInfo>?> GetRecentUsersAsync(int count = 5)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/users/recent?count={count}", Method.Get);
        var response = await _restClient.ExecuteAsync<List<UserInfo>>(request);
        return response.IsSuccessful ? response.Data : null;
    }

    public async Task<bool> CreateUserAsync(UserForm userForm)
    {
        var request = await CreateAuthenticatedRequestAsync("api/users", Method.Post);
        request.AddJsonBody(userForm);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> UpdateUserAsync(int userId, UserForm userForm)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/users/{userId}", Method.Put);
        request.AddJsonBody(userForm);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        try
        {
            Console.WriteLine($"API: Attempting to delete user with ID: {userId}");
            var request = await CreateAuthenticatedRequestAsync($"api/users/{userId}", Method.Delete);
            var response = await _restClient.ExecuteAsync(request);
            
            Console.WriteLine($"API: Delete response status: {response.StatusCode}");
            Console.WriteLine($"API: Delete response success: {response.IsSuccessful}");
            
            if (!response.IsSuccessful)
            {
                var errorContent = response.Content;
                Console.WriteLine($"API: Delete error content: {errorContent}");
                
                // If it's a 400 Bad Request, it might be a business logic error
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    throw new InvalidOperationException(errorContent);
                }
            }
            
            return response.IsSuccessful;
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw business logic exceptions
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API: Exception during delete: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ToggleUserStatusAsync(int userId)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/users/{userId}/toggle-status", Method.Post);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> ChangeUserPasswordAsync(int userId, string newPassword)
    {
        var request = await CreateAuthenticatedRequestAsync($"api/users/{userId}/change-password", Method.Post);
        var requestBody = new { newPassword, confirmPassword = newPassword };
        request.AddJsonBody(requestBody);
        var response = await _restClient.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<(bool Success, string Message)> ChangePasswordAsync(ChangePasswordRequest request)
    {
        var restRequest = await CreateAuthenticatedRequestAsync("api/auth/change-password", Method.Post);
        restRequest.AddJsonBody(request);
        var response = await _restClient.ExecuteAsync<AuthResponse>(restRequest);
        
        if (response.IsSuccessful)
        {
            return (true, response.Data?.Message ?? "Password changed successfully.");
        }
        else
        {
            return (false, response.Data?.Message ?? "An unknown error occurred.");
        }
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var restRequest = await CreateAuthenticatedRequestAsync("api/auth/reset-password", Method.Post);
        restRequest.AddJsonBody(request);
        var response = await _restClient.ExecuteAsync(restRequest);
        if (response.IsSuccessful)
        {
            return (true, "Password reset successfully.");
        }
        else
        {
            return (false, "Failed to reset password.");
        }
    }

    // Scheduling Methods
    public async Task<T?> GetAsync<T>(string endpoint, object? parameters = null)
    {
        if (IsServerSide())
        {
            Console.WriteLine($"⚠️ GetAsync called during SSR for {endpoint}");
            return default(T);
        }

        try
        {
            Console.WriteLine($"🌐 Making GET request to: api/{endpoint}");
            var request = await CreateAuthenticatedRequestAsync($"api/{endpoint}", Method.Get);
            
            if (parameters != null)
            {
                foreach (var prop in parameters.GetType().GetProperties())
                {
                    var value = prop.GetValue(parameters);
                    if (value != null)
                    {
                        request.AddParameter(prop.Name, value.ToString());
                        Console.WriteLine($"📝 Added parameter: {prop.Name} = {value}");
                    }
                }
            }
            
            var response = await _restClient.ExecuteAsync<T>(request);
            Console.WriteLine($"📡 Response Status: {response.StatusCode}, Success: {response.IsSuccessful}");
            
            if (!response.IsSuccessful)
            {
                Console.WriteLine($"❌ API Error: {response.ErrorMessage}");
                Console.WriteLine($"📄 Response Content: {response.Content}");
            }
            
            return response.Data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 Error in GetAsync for {endpoint}: {ex.Message}");
            return default(T);
        }
    }

    public async Task<T?> PostAsync<T>(string endpoint, object data)
    {
        if (IsServerSide())
        {
            Console.WriteLine($"⚠️ PostAsync called during SSR for {endpoint}");
            return default(T);
        }

        try
        {
            Console.WriteLine($"🌐 Making POST request to: api/{endpoint}");
            var request = await CreateAuthenticatedRequestAsync($"api/{endpoint}", Method.Post);
            request.AddJsonBody(data);
            
            var response = await _restClient.ExecuteAsync<T>(request);
            Console.WriteLine($"📡 Response Status: {response.StatusCode}, Success: {response.IsSuccessful}");
            
            if (!response.IsSuccessful)
            {
                Console.WriteLine($"❌ API Error: {response.ErrorMessage}");
                Console.WriteLine($"📄 Response Content: {response.Content}");
            }
            
            return response.Data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 Error in PostAsync for {endpoint}: {ex.Message}");
            return default(T);
        }
    }

    public async Task<T?> PutAsync<T>(string endpoint, object data)
    {
        if (IsServerSide())
        {
            Console.WriteLine($"⚠️ PutAsync called during SSR for {endpoint}");
            return default(T);
        }

        try
        {
            Console.WriteLine($"🌐 Making PUT request to: api/{endpoint}");
            var request = await CreateAuthenticatedRequestAsync($"api/{endpoint}", Method.Put);
            request.AddJsonBody(data);
            
            var response = await _restClient.ExecuteAsync<T>(request);
            Console.WriteLine($"📡 Response Status: {response.StatusCode}, Success: {response.IsSuccessful}");
            
            if (!response.IsSuccessful)
            {
                Console.WriteLine($"❌ API Error: {response.ErrorMessage}");
                Console.WriteLine($"📄 Response Content: {response.Content}");
            }
            
            return response.Data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 Error in PutAsync for {endpoint}: {ex.Message}");
            return default(T);
        }
    }

    public async Task<bool> DeleteAsync(string endpoint)
    {
        if (IsServerSide())
        {
            Console.WriteLine($"⚠️ DeleteAsync called during SSR for {endpoint}");
            return false;
        }

        try
        {
            Console.WriteLine($"🌐 Making DELETE request to: api/{endpoint}");
            var request = await CreateAuthenticatedRequestAsync($"api/{endpoint}", Method.Delete);
            var response = await _restClient.ExecuteAsync(request);
            Console.WriteLine($"📡 Response Status: {response.StatusCode}, Success: {response.IsSuccessful}");
            
            if (!response.IsSuccessful)
            {
                Console.WriteLine($"❌ API Error: {response.ErrorMessage}");
                Console.WriteLine($"📄 Response Content: {response.Content}");
            }
            
            return response.IsSuccessful;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 Error in DeleteAsync for {endpoint}: {ex.Message}");
            return false;
        }
    }

    // Category Management Methods
    public async Task<CategoryListResponse?> GetCategoriesAsync()
    {
        try
        {
            var request = await CreateAuthenticatedRequestAsync("api/category", Method.Get);
            var response = await _restClient.ExecuteAsync<CategoryListResponse>(request);
            return response.IsSuccessful ? response.Data : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting categories: {ex.Message}");
            return null;
        }
    }

    public async Task<CategoryListResponse?> GetParentCategoriesAsync()
    {
        try
        {
            var request = await CreateAuthenticatedRequestAsync("api/category/parents", Method.Get);
            var response = await _restClient.ExecuteAsync<CategoryListResponse>(request);
            return response.IsSuccessful ? response.Data : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting parent categories: {ex.Message}");
            return null;
        }
    }

    public async Task<CategoryResponse?> CreateCategoryAsync(CreateCategoryRequest request)
    {
        try
        {
            var restRequest = await CreateAuthenticatedRequestAsync("api/category", Method.Post);
            restRequest.AddJsonBody(request);
            var response = await _restClient.ExecuteAsync<CategoryResponse>(restRequest);
            return response.IsSuccessful ? response.Data : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating category: {ex.Message}");
            return null;
        }
    }

    public async Task<CategoryResponse?> UpdateCategoryAsync(UpdateCategoryRequest request)
    {
        try
        {
            var restRequest = await CreateAuthenticatedRequestAsync("api/category", Method.Put);
            restRequest.AddJsonBody(request);
            var response = await _restClient.ExecuteAsync<CategoryResponse>(restRequest);
            return response.IsSuccessful ? response.Data : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating category: {ex.Message}");
            return null;
        }
    }

    public async Task<(bool Success, string Message)> DeleteCategoryAsync(int categoryId)
    {
        try
        {
            var request = await CreateAuthenticatedRequestAsync($"api/category/{categoryId}", Method.Delete);
            var response = await _restClient.ExecuteAsync(request);
            
            if (response.IsSuccessful)
            {
                return (true, "Category deleted successfully");
            }
            else
            {
                var errorContent = response.Content;
                if (!string.IsNullOrEmpty(errorContent) && errorContent.Contains("message"))
                {
                    try
                    {
                        var errorResponse = System.Text.Json.JsonSerializer.Deserialize<dynamic>(errorContent);
                        return (false, errorResponse?.GetProperty("message").GetString() ?? "Failed to delete category");
                    }
                    catch
                    {
                        return (false, "Failed to delete category");
                    }
                }
                return (false, "Failed to delete category");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting category: {ex.Message}");
            return (false, $"Error: {ex.Message}");
        }
    }

    // API Logs Methods
    public async Task<ApiLogListResponseDto?> GetApiLogsAsync(ApiLogFilterDto filter)
    {
        try
        {
            var queryParams = new List<string>();
            queryParams.Add($"page={filter.Page}");
            queryParams.Add($"pageSize={filter.PageSize}");
            
            if (!string.IsNullOrEmpty(filter.Search))
                queryParams.Add($"search={Uri.EscapeDataString(filter.Search)}");
            
            if (!string.IsNullOrEmpty(filter.Method))
                queryParams.Add($"method={filter.Method}");
            
            if (filter.StatusCode.HasValue)
                queryParams.Add($"statusCode={filter.StatusCode.Value}");
            
            var queryString = string.Join("&", queryParams);
            var endpoint = $"api/apilogs?{queryString}";
            
            var request = await CreateAuthenticatedRequestAsync(endpoint, Method.Get);
            var response = await _restClient.ExecuteAsync<ApiLogListResponseDto>(request);
            
            return response.Data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting API logs: {ex.Message}");
            return null;
        }
    }

    public async Task<ApiLogDto?> GetApiLogAsync(int logId)
    {
        try
        {
            var request = await CreateAuthenticatedRequestAsync($"api/apilogs/{logId}", Method.Get);
            var response = await _restClient.ExecuteAsync<ApiLogDto>(request);
            
            return response.Data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting API log: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> DeleteApiLogAsync(int logId)
    {
        try
        {
            var request = await CreateAuthenticatedRequestAsync($"api/apilogs/{logId}", Method.Delete);
            var response = await _restClient.ExecuteAsync(request);
            
            return response.IsSuccessful;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting API log: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ClearApiLogsAsync(int? olderThanDays = null)
    {
        try
        {
            var endpoint = "api/apilogs/clear";
            if (olderThanDays.HasValue)
            {
                endpoint += $"?olderThanDays={olderThanDays.Value}";
            }
            
            var request = await CreateAuthenticatedRequestAsync(endpoint, Method.Post);
            var response = await _restClient.ExecuteAsync(request);
            
            return response.IsSuccessful;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error clearing API logs: {ex.Message}");
            return false;
        }
    }
}