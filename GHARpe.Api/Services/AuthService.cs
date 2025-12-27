using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using GHARpe.Api.Data;
using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace GHARpe.Api.Services;

public class AuthService : IAuthService
{
    private readonly JobDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(JobDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    private bool VerifyPasswordOld(string password, string hash)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var hashedPassword = Convert.ToBase64String(hashedBytes);
        return hashedPassword == hash;
    }

    private (bool IsVerified, bool NeedsMigration) VerifyPasswordUnified(string password, string storedHash)
    {
        // First, try verifying with the new PBKDF2 method.
        // We need a try-catch because the old hash format will throw an exception.
        try
        {
            if (VerifyPassword(password, storedHash))
            {
                // It's a valid, new-format password.
                return (true, false);
            }
        }
        catch (FormatException)
        {
            // This likely means it's an old SHA256 hash.
            // We'll ignore this and proceed to check the old format.
        }
        catch (Exception)
        {
            // Other exceptions during verification.
            return (false, false);
        }

        // If new verification fails, try the old method.
        if (VerifyPasswordOld(password, storedHash))
        {
            // It's a valid, old-format password that needs to be migrated.
            return (true, true);
        }

        // If both fail, the password is incorrect.
        return (false, false);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

        if (user == null)
        {
            return new AuthResponse { Success = false, Message = "Invalid email or password" };
        }

        var verificationResult = VerifyPasswordUnified(request.Password, user.PasswordHash);

        if (!verificationResult.IsVerified)
        {
            return new AuthResponse { Success = false, Message = "Invalid email or password" };
        }

        // If the password was correct but used the old hash, migrate it.
        if (verificationResult.NeedsMigration)
        {
            user.PasswordHash = HashPassword(request.Password);
        }

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            Success = true,
            Token = token,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            Message = "Login successful"
        };
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Check if email already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Email already exists"
            };
        }

        var user = new User
        {
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = HashPassword(request.Password),
            Role = UserRoles.User, // Default role
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            Success = true,
            Token = token,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            Message = "Registration successful"
        };
    }

    public async Task<UserInfo?> GetUserInfoAsync(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return null;
        }

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "your-secret-key-here");
            
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var userId = int.Parse(jwtToken.Claims.First(x => x.Type == "userId").Value);

            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsActive)
            {
                return null;
            }
            
            return new UserInfo
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                AvatarUrl = user.AvatarUrl,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            };
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        var userInfo = await GetUserInfoAsync(token);
        return userInfo != null;
    }

    public string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "your-secret-key-here");
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("userId", user.Id.ToString()),
                new Claim("email", user.Email),
                new Claim("role", user.Role),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string HashPassword(string password)
    {
        // Use a secure password hashing algorithm like PBKDF2
        byte[] salt = new byte[16];
        RandomNumberGenerator.Fill(salt);

        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(20);

        byte[] hashBytes = new byte[36];
        Array.Copy(salt, 0, hashBytes, 0, 16);
        Array.Copy(hash, 0, hashBytes, 16, 20);

        return Convert.ToBase64String(hashBytes);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        /* Fetch the stored value */
        string savedPasswordHash = hashedPassword;
        /* Extract the bytes */
        byte[] hashBytes = Convert.FromBase64String(savedPasswordHash);
        /* Get the salt */
        byte[] salt = new byte[16];
        Array.Copy(hashBytes, 0, salt, 0, 16);
        /* Compute the hash on the password the user entered */
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(20);
        /* Compare the results */
        for (int i=0; i < 20; i++)
            if (hashBytes[i+16] != hash[i])
                return false;
        return true;
    }

    // User Management Methods
    public async Task<List<UserInfo>> GetAllUsersAsync()
    {
        // Filter out only @example.com seed data users, but include admin user
        var users = await _context.Users
            .Where(u => !u.Email.EndsWith("@example.com"))
            .ToListAsync();
        return users.Select(u => new UserInfo
        {
            Id = u.Id,
            Email = u.Email,
            FullName = u.FullName,
            Role = u.Role,
            AvatarUrl = u.AvatarUrl,
            CreatedAt = u.CreatedAt,
            LastLoginAt = u.LastLoginAt,
            IsActive = u.IsActive
        }).ToList();
    }

    public async Task<List<UserInfo>> GetRecentUsersAsync(int count = 5)
    {
        // Filter out only @example.com seed data users, but include admin user
        var users = await _context.Users
            .Where(u => !u.Email.EndsWith("@example.com"))
            .OrderByDescending(u => u.CreatedAt)
            .Take(count)
            .ToListAsync();
        
        return users.Select(u => new UserInfo
        {
            Id = u.Id,
            Email = u.Email,
            FullName = u.FullName,
            Role = u.Role,
            AvatarUrl = u.AvatarUrl,
            CreatedAt = u.CreatedAt,
            LastLoginAt = u.LastLoginAt,
            IsActive = u.IsActive
        }).ToList();
    }

    public async Task<bool> CreateUserAsync(UserForm userForm)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(userForm.Email) || string.IsNullOrWhiteSpace(userForm.FullName))
            {
                return false;
            }

            // Check if email already exists
            var existingEmail = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == userForm.Email.ToLower());
            if (existingEmail != null)
            {
                return false;
            }

            // Validate role
            if (string.IsNullOrWhiteSpace(userForm.Role) || 
                (userForm.Role != UserRoles.Admin && userForm.Role != UserRoles.User))
            {
                return false;
            }

            var user = new User
            {
                Email = userForm.Email.ToLower().Trim(),
                FullName = userForm.FullName.Trim(),
                PasswordHash = HashPassword(userForm.Password ?? "TempPassword123!"),
                Role = userForm.Role,
                AvatarUrl = userForm.AvatarUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            // Log the exception for debugging
            Console.WriteLine($"Error creating user: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(int userId, UserForm userForm)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(userForm.Email) || string.IsNullOrWhiteSpace(userForm.FullName))
            {
                return false;
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }

            // Check if email is taken by another user
            var existingEmail = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == userForm.Email.ToLower() && u.Id != userId);
            if (existingEmail != null)
            {
                return false;
            }

            // Validate role
            if (string.IsNullOrWhiteSpace(userForm.Role) || 
                (userForm.Role != UserRoles.Admin && userForm.Role != UserRoles.User))
            {
                return false;
            }

            user.Email = userForm.Email.ToLower().Trim();
            user.FullName = userForm.FullName.Trim();
            user.Role = userForm.Role;
            user.AvatarUrl = userForm.AvatarUrl;

            // Only update password if provided
            if (!string.IsNullOrEmpty(userForm.Password))
            {
                user.PasswordHash = HashPassword(userForm.Password);
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            // Log the exception for debugging
            Console.WriteLine($"Error updating user: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }

            // Prevent deletion of the last admin user
            if (user.Role == UserRoles.Admin)
            {
                var adminCount = await _context.Users.CountAsync(u => u.Role == UserRoles.Admin && u.IsActive);
                if (adminCount <= 1)
                {
                    throw new InvalidOperationException("Cannot delete the last active admin user");
                }
            }

            // Check for related records and handle them
            // Delete related Jobs where user is the poster
            var userJobs = await _context.Jobs.Where(j => j.PosterId == userId).ToListAsync();
            if (userJobs.Any())
            {
                _context.Jobs.RemoveRange(userJobs);
            }

            // Delete related Quotes where user is the submitter
            var userQuotes = await _context.Quotes.Where(q => q.SubmittedByUserId == userId).ToListAsync();
            if (userQuotes.Any())
            {
                _context.Quotes.RemoveRange(userQuotes);
            }

            // Delete related Leads where user is referenced
            var userLeads = await _context.Leads.Where(l => l.UserId == userId).ToListAsync();
            if (userLeads.Any())
            {
                _context.Leads.RemoveRange(userLeads);
            }

            // Delete related ScheduledJobs where user is assigned or creator
            var userScheduledJobs = await _context.ScheduledJobs
                .Where(sj => sj.AssignedToUserId == userId || sj.CreatedByUserId == userId)
                .ToListAsync();
            if (userScheduledJobs.Any())
            {
                _context.ScheduledJobs.RemoveRange(userScheduledJobs);
            }

            // Now delete the user
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            // Log the exception for debugging
            Console.WriteLine($"Error deleting user: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ToggleUserStatusAsync(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ChangeUserPasswordAsync(int userId, string newPassword)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.PasswordHash = HashPassword(newPassword);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ChangeCurrentUserPasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return false;
        }

        user.PasswordHash = HashPassword(request.NewPassword);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordRequest request)
    {
        try
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
            {
                return (false, "User not found");
            }

            user.PasswordHash = HashPassword(request.NewPassword);
            await _context.SaveChangesAsync();

            return (true, "Password reset successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error resetting password: {ex.Message}");
        }
    }
}