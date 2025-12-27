using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GHARpe.Api.Data;
using GHARpe.Api.Attributes;
using GHARpe.Shared.Models;
using GHARpe.Shared.DTOs;

namespace GHARpe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApiLogsController : ControllerBase
{
    private readonly JobDbContext _context;
    private readonly ILogger<ApiLogsController> _logger;

    public ApiLogsController(JobDbContext context, ILogger<ApiLogsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiLogListResponseDto>> GetApiLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] string? method = null,
        [FromQuery] int? statusCode = null)
    {
        try
        {
            var query = _context.ApiLogs.AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(log => 
                    log.Endpoint.Contains(search) ||
                    (log.User != null && log.User.Contains(search)) ||
                    (log.IpAddress != null && log.IpAddress.Contains(search)));
            }

            if (!string.IsNullOrEmpty(method))
            {
                query = query.Where(log => log.Method == method);
            }

            if (statusCode.HasValue)
            {
                query = query.Where(log => log.StatusCode == statusCode.Value);
            }

            // Get total count for pagination
            var totalCount = await query.CountAsync();

            // Apply pagination and ordering
            var logs = await query
                .OrderByDescending(log => log.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(log => new ApiLogDto
                {
                    Id = log.Id,
                    Endpoint = log.Endpoint,
                    Method = log.Method,
                    StatusCode = log.StatusCode,
                    User = log.User,
                    Timestamp = log.Timestamp,
                    IpAddress = log.IpAddress,
                    RequestBody = log.RequestBody,
                    ResponseBody = log.ResponseBody
                })
                .ToListAsync();

            var response = new ApiLogListResponseDto
            {
                Logs = logs,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving API logs");
            return StatusCode(500, "An error occurred while retrieving API logs");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiLogDto>> GetApiLog(int id)
    {
        try
        {
            var log = await _context.ApiLogs
                .Where(l => l.Id == id)
                .Select(log => new ApiLogDto
                {
                    Id = log.Id,
                    Endpoint = log.Endpoint,
                    Method = log.Method,
                    StatusCode = log.StatusCode,
                    User = log.User,
                    Timestamp = log.Timestamp,
                    IpAddress = log.IpAddress,
                    RequestBody = log.RequestBody,
                    ResponseBody = log.ResponseBody
                })
                .FirstOrDefaultAsync();

            if (log == null)
            {
                return NotFound($"API log with ID {id} not found");
            }

            return Ok(log);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving API log with ID {LogId}", id);
            return StatusCode(500, "An error occurred while retrieving the API log");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteApiLog(int id)
    {
        try
        {
            var log = await _context.ApiLogs.FindAsync(id);
            if (log == null)
            {
                return NotFound($"API log with ID {id} not found");
            }

            _context.ApiLogs.Remove(log);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting API log with ID {LogId}", id);
            return StatusCode(500, "An error occurred while deleting the API log");
        }
    }

    [HttpPost("clear")]
    public async Task<ActionResult> ClearApiLogs([FromQuery] int? olderThanDays = null)
    {
        try
        {
            var query = _context.ApiLogs.AsQueryable();

            if (olderThanDays.HasValue)
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays.Value);
                query = query.Where(log => log.Timestamp < cutoffDate);
            }

            var logsToDelete = await query.ToListAsync();
            _context.ApiLogs.RemoveRange(logsToDelete);
            await _context.SaveChangesAsync();

            return Ok(new { DeletedCount = logsToDelete.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing API logs");
            return StatusCode(500, "An error occurred while clearing API logs");
        }
    }
}