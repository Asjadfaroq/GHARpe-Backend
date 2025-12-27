using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.Models;

public class Lead
{
    public int LeadId { get; set; }
    
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    
    public DateTime FavoritedAt { get; set; } = DateTime.UtcNow;
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}