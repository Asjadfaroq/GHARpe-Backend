using Microsoft.AspNetCore.Mvc;
using GHARpe.Api.Attributes;
using GHARpe.Api.Services;
using GHARpe.Shared.DTOs;
using GHARpe.Shared.Models;

namespace GHARpe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(UserRoles.Admin)] // Apply admin authorization at controller level
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;

    public UsersController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserInfo>>> GetUsers()
    {
        // User info is already available from the AuthorizeAttribute
        var users = await _authService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("recent")]
    public async Task<ActionResult<List<UserInfo>>> GetRecentUsers([FromQuery] int count = 5)
    {
        var users = await _authService.GetRecentUsersAsync(count);
        return Ok(users);
    }

    [HttpPost]
    public async Task<ActionResult<bool>> CreateUser([FromBody] UserForm userForm)
    {
        var success = await _authService.CreateUserAsync(userForm);
        return Ok(success);
    }

    [HttpPut("{userId}")]
    public async Task<ActionResult<bool>> UpdateUser(int userId, [FromBody] UserForm userForm)
    {
        var success = await _authService.UpdateUserAsync(userId, userForm);
        return Ok(success);
    }

    [HttpDelete("{userId}")]
    public async Task<ActionResult<bool>> DeleteUser(int userId)
    {
        try
        {
            var currentUser = (UserInfo?)HttpContext.Items["UserInfo"];
            
            // Prevent admin from deleting themselves
            if (currentUser?.Id == userId)
            {
                return BadRequest("Cannot delete your own account");
            }

            var success = await _authService.DeleteUserAsync(userId);
            if (success)
            {
                return Ok(new { success = true, message = "User deleted successfully" });
            }
            else
            {
                return BadRequest("Failed to delete user. User may not exist.");
            }
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in DeleteUser: {ex.Message}");
            return StatusCode(500, "An internal error occurred while deleting the user");
        }
    }

    [HttpPost("{userId}/toggle-status")]
    public async Task<ActionResult<bool>> ToggleUserStatus(int userId)
    {
        var success = await _authService.ToggleUserStatusAsync(userId);
        return Ok(success);
    }

    [HttpPost("{userId}/change-password")]
    public async Task<ActionResult<bool>> ChangeUserPassword(int userId, [FromBody] ChangePasswordRequest request)
    {
        var success = await _authService.ChangeUserPasswordAsync(userId, request.NewPassword);
        return Ok(success);
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<object>> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var (success, message) = await _authService.ResetPasswordAsync(request);
        return Ok(new { success, message });
    }
}