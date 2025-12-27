using GHARpe.Shared.Models;

namespace GHARpe.Shared.DTOs;

public class CreateScheduledJobRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? JobType { get; set; }
    public string? Location { get; set; }
    public string? Priority { get; set; }
    public string? Notes { get; set; }
    public int AssignedToUserId { get; set; }
    public List<string>? Tags { get; set; }
}

public class UpdateScheduledJobRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? JobType { get; set; }
    public string? Location { get; set; }
    public string? Priority { get; set; }
    public string? Notes { get; set; }
    public int AssignedToUserId { get; set; }
    public List<string>? Tags { get; set; }
}

public class ScheduledJobResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? JobType { get; set; }
    public string? Location { get; set; }
    public string? Priority { get; set; }
    public string? Notes { get; set; }
    public string? WorkerNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // User information
    public UserSummary AssignedToUser { get; set; } = new();
    public UserSummary CreatedByUser { get; set; } = new();
    
    // Tags
    public List<JobTagResponse> Tags { get; set; } = new();
}

public class UserSummary
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}

public class JobTagResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}

public class JobScheduleRequest
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? UserId { get; set; }
    public string? Status { get; set; }
    public string? JobType { get; set; }
    public string? Priority { get; set; }
}

public class JobScheduleResponse
{
    public List<ScheduledJobResponse> Jobs { get; set; } = new();
    public List<UserSummary> AvailableUsers { get; set; } = new();
    public Dictionary<string, int> StatusCounts { get; set; } = new();
    public Dictionary<string, int> PriorityCounts { get; set; } = new();
}

public class UpdateJobStatusRequest
{
    public int JobId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? WorkerNotes { get; set; }
}

public class JobCalendarEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? JobType { get; set; }
    public string? Priority { get; set; }
    public string? Location { get; set; }
    public string AssignedToUserName { get; set; } = string.Empty;
    public int AssignedToUserId { get; set; }
    public string Color { get; set; } = "#3B82F6"; // Default color
    public List<string> Tags { get; set; } = new();
} 