using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.Models;

public class Job
{
    public int JobId { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    public int PosterId { get; set; }
    public User Poster { get; set; } = null!;
    
    public DateTime PostedDate { get; set; } = DateTime.UtcNow;
    
    public int QuotesCount { get; set; } = 0;
    
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = JobListingStatus.PendingApproval;
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    

    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? Address { get; set; }
    
    [StringLength(20)]
    public string? PhoneNumber { get; set; }
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    [StringLength(500)]
    public string? Measurements { get; set; }
    
    public DateTime? Deadline { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public List<Quote> Quotes { get; set; } = new();
    public List<Lead> Leads { get; set; } = new();
}

public static class JobListingStatus
{
    public const string PendingApproval = "Pending Approval";
    public const string AcceptingQuotes = "Accepting Quotes";
    public const string InProgress = "In Progress";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string OnHold = "On Hold";
    
    public static readonly List<string> AllStatuses = new()
    {
        PendingApproval,
        AcceptingQuotes,
        InProgress,
        Completed,
        Cancelled,
        OnHold
    };
}