using Microsoft.AspNetCore.Components.Authorization;
using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.JSInterop;

namespace GHARpe.AdminPortal.Services;

public class AuthenticationStateProvider : Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider
{
    private readonly IApiService _apiService;
    private readonly IJSRuntime _jsRuntime;
    private UserInfo? _currentUser;
    private bool _isInitialized = false;
    private readonly SemaphoreSlim _initSemaphore = new SemaphoreSlim(1, 1);

    public AuthenticationStateProvider(IApiService apiService, IJSRuntime jsRuntime)
    {
        _apiService = apiService;
        _jsRuntime = jsRuntime;
    }

    public bool IsAuthenticated => _currentUser != null;
    public bool IsAdmin => _currentUser?.Role == UserRoles.Admin;
    public UserInfo? CurrentUser => _currentUser;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_isInitialized)
        {
            await InitializeAsync();
        }

        if (_currentUser == null)
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, _currentUser.Email),
            new Claim(ClaimTypes.Role, _currentUser.Role),
            new Claim("UserId", _currentUser.Id.ToString())
        };

        var identity = new ClaimsIdentity(claims, "Bearer");
        var principal = new ClaimsPrincipal(identity);

        return new AuthenticationState(principal);
    }

    public async Task InitializeAsync()
    {
        // Use semaphore to prevent multiple simultaneous initializations
        await _initSemaphore.WaitAsync();
        
        try
        {
            if (_isInitialized)
            {
                return;
            }

            // Check if we're in a browser context before calling JavaScript
            try
            {
                var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
                
                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        var user = await _apiService.GetCurrentUserAsync();
                        if (user != null && user.IsActive)
                        {
                            _currentUser = user;
                            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
                        }
                        else
                        {
                            // Token is invalid or user is inactive, clear it
                            await ClearAuthenticationStateAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error during authentication initialization: {ex.Message}");
                        // Token is invalid, clear it
                        await ClearAuthenticationStateAsync();
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued at this time"))
            {
                // We're in SSR mode, skip JavaScript calls
                Console.WriteLine("Skipping JavaScript calls during SSR");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during authentication initialization: {ex.Message}");
            // Silently handle errors during initialization
        }
        finally
        {
            _isInitialized = true;
            _initSemaphore.Release();
        }
    }

    public async Task SetAuthenticationStateAsync(AuthResponse authResponse)
    {
        if (authResponse.Success && !string.IsNullOrEmpty(authResponse.Token))
        {
            _currentUser = new UserInfo
            {
                Id = 0, // Will be set by the API call
                Email = authResponse.Email,
                FullName = authResponse.FullName,
                Role = authResponse.Role,
                IsActive = true
            };

            await SetInStorage("authToken", authResponse.Token);
            
            // Get the complete user info from the API
            try
            {
                var user = await _apiService.GetCurrentUserAsync();
                if (user != null)
                {
                    _currentUser = user;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user info after login: {ex.Message}");
            }
            
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }

    public async Task ClearAuthenticationStateAsync()
    {
        _currentUser = null;
        await RemoveFromStorage("authToken");
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    private async Task SetInStorage(string key, string value)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, value);
        }
        catch
        {
            // Silently handle storage errors
        }
    }

    private async Task RemoveFromStorage(string key)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", key);
        }
        catch
        {
            // Silently handle storage errors
        }
    }
} 