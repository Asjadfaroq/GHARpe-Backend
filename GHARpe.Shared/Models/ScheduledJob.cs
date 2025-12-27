using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.Models;

public class ScheduledJob
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [Required]
    public DateTime StartTime { get; set; }
    
    [Required]
    public DateTime EndTime { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Pending"; // Pending, In Progress, Completed, Cancelled
    
    [StringLength(100)]
    public string? JobType { get; set; } // e.g., "On-site", "Remote", "Maintenance", "Inspection"
    
    [StringLength(500)]
    public string? Location { get; set; }
    
    [StringLength(100)]
    public string? Priority { get; set; } // "Low", "Medium", "High", "Urgent"
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    [StringLength(1000)]
    public string? WorkerNotes { get; set; } // Notes added by the worker
    
    // User assignment
    public int AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }
    
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
    
    // Tags for categorization
    public List<JobTag> Tags { get; set; } = new();
}

public class JobTag
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(7)]
    public string Color { get; set; } = "#3B82F6"; // Default blue color
    
    public int ScheduledJobId { get; set; }
    public ScheduledJob? ScheduledJob { get; set; }
}

public static class JobStatus
{
    public const string Pending = "Pending";
    public const string InProgress = "In Progress";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}

public static class JobPriority
{
    public const string Low = "Low";
    public const string Medium = "Medium";
    public const string High = "High";
    public const string Urgent = "Urgent";
}

public static class JobType
{
    public const string OnSite = "On-site";
    public const string Remote = "Remote";
    public const string Maintenance = "Maintenance";
    public const string Inspection = "Inspection";
    public const string Emergency = "Emergency";
    public const string Regular = "Regular";
} 