using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.Models;

public class Quote
{
    public int QuoteId { get; set; }
    
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    
    public int SubmittedByUserId { get; set; }
    public User SubmittedBy { get; set; } = null!;
    
    [Required]
    public decimal Amount { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = QuoteStatus.Pending;
    
    public DateTime DateSubmitted { get; set; } = DateTime.UtcNow;
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public static class QuoteStatus
{
    public const string Pending = "Pending";
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";
    public const string Withdrawn = "Withdrawn";
    
    public static readonly List<string> AllStatuses = new()
    {
        Pending,
        Accepted,
        Rejected,
        Withdrawn
    };
}