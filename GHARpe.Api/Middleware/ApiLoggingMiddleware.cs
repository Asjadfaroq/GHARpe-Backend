using GHARpe.Api.Data;
using GHARpe.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace GHARpe.Api.Middleware;

public class ApiLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiLoggingMiddleware> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public ApiLoggingMiddleware(RequestDelegate next, ILogger<ApiLoggingMiddleware> logger, IServiceScopeFactory serviceScopeFactory)
    {
        _next = next;
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only log API requests
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        var apiLog = new ApiLog
        {
            Endpoint = context.Request.Path + context.Request.QueryString,
            Method = context.Request.Method,
            Timestamp = DateTime.UtcNow,
            IpAddress = GetClientIpAddress(context),
            User = GetAuthenticatedUser(context)
        };

        // Capture request body
        string requestBody = string.Empty;
        if (context.Request.ContentLength > 0 && 
            (context.Request.Method == "POST" || context.Request.Method == "PUT" || context.Request.Method == "PATCH"))
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
            
            // Truncate large request bodies
            if (requestBody.Length > 5000)
            {
                requestBody = requestBody.Substring(0, 5000) + "... [truncated]";
            }
        }
        apiLog.RequestBody = requestBody;

        // Capture response
        var originalResponseBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await _next(context);
            
            apiLog.StatusCode = context.Response.StatusCode;
            
            // Capture response body
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
            
            // Truncate large response bodies
            if (responseBody.Length > 5000)
            {
                responseBody = responseBody.Substring(0, 5000) + "... [truncated]";
            }
            apiLog.ResponseBody = responseBody;
            
            // Copy response back to original stream
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalResponseBodyStream);
        }
        catch (Exception ex)
        {
            apiLog.StatusCode = 500;
            apiLog.ResponseBody = $"Exception: {ex.Message}";
            throw;
        }
        finally
        {
            // Log to database
            await LogToDatabase(apiLog);
        }
    }

    private string? GetClientIpAddress(HttpContext context)
    {
        // Check for forwarded IP first (in case of proxy/load balancer)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp;
        }

        return context.Connection.RemoteIpAddress?.ToString();
    }

    private string? GetAuthenticatedUser(HttpContext context)
    {
        if (context.User?.Identity?.IsAuthenticated == true)
        {
            // Try to get email first (check both standard and custom claim types)
            var emailClaim = context.User.Claims.FirstOrDefault(c => 
                c.Type == "email" || 
                c.Type == System.Security.Claims.ClaimTypes.Email)?.Value;
            if (!string.IsNullOrEmpty(emailClaim))
                return emailClaim;
            
            // Try to get name claim
            var nameClaim = context.User.Claims.FirstOrDefault(c => 
                c.Type == System.Security.Claims.ClaimTypes.Name || 
                c.Type == "name" || 
                c.Type == "username")?.Value;
            if (!string.IsNullOrEmpty(nameClaim))
                return nameClaim;
            
            // Fallback to userId
            var userIdClaim = context.User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (!string.IsNullOrEmpty(userIdClaim))
                return $"User #{userIdClaim}";
        }
        
        return null;
    }

    private async Task LogToDatabase(ApiLog apiLog)
    {
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<JobDbContext>();
            
            context.ApiLogs.Add(apiLog);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log API request to database");
        }
    }
}