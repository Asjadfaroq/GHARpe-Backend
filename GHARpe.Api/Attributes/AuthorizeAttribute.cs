using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using GHARpe.Api.Services;

namespace GHARpe.Api.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string[] _roles;

    public AuthorizeAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
        
        var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();
        Console.WriteLine($"Authorization header: {authHeader}");
        
        var token = authHeader?.Split(" ").Last();
        Console.WriteLine($"Extracted token: {token}");
        
        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("No token found in Authorization header");
            context.Result = new UnauthorizedResult();
            return;
        }

        var userInfo = await authService.GetUserInfoAsync(token);
        Console.WriteLine($"User info from token: {userInfo?.Email ?? "null"}");
        
        if (userInfo == null)
        {
            Console.WriteLine("Token validation failed - user info is null");
            context.Result = new UnauthorizedResult();
            return;
        }

        // Check if user has required role
        if (_roles.Length > 0 && !_roles.Contains(userInfo.Role))
        {
            Console.WriteLine($"User {userInfo.Email} does not have required role. Required: {string.Join(", ", _roles)}, Has: {userInfo.Role}");
            context.Result = new ForbidResult();
            return;
        }

        // Store user info in HttpContext for later use
        context.HttpContext.Items["UserInfo"] = userInfo;
        Console.WriteLine($"Authorization successful for user: {userInfo.Email}");
    }
} 