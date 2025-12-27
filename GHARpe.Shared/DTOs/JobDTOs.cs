using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.DTOs;

public class JobListingDto
{
    public int JobId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Poster { get; set; } = string.Empty;
    public DateTime PostedDate { get; set; }
    public int QuotesCount { get; set; }
    public string City { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

}

public class JobFilterDto
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public string? Categories { get; set; }
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class JobListingResponseDto
{
    public List<JobListingDto> Jobs { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

public class JobDetailDto
{
    public int JobId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PostedDate { get; set; }
    public decimal Budget { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Notes { get; set; }
    public string? Measurements { get; set; }
    public DateTime? Deadline { get; set; }
    public string City { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    
    // Category information
    public CategoryDetailDto Category { get; set; } = new();
    
    // Poster information
    public UserDetailDto Poster { get; set; } = new();
    
    // Quotes and Leads
    public List<QuoteDto> Quotes { get; set; } = new();
    public List<LeadDto> Leads { get; set; } = new();
    public int QuotesCount { get; set; }
    public int LeadsCount { get; set; }
}

public class CategoryDetailDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
}

public class UserDetailDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}

public class QuoteDto
{
    public int QuoteId { get; set; }
    public DateTime DateSubmitted { get; set; }
    public string SubmittedBy { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    
    // Navigation properties
    public UserDetailDto? SubmittedByUser { get; set; }
}

public class LeadDto
{
    public int LeadId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime FavoritedAt { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public UserDetailDto? User { get; set; }
}

public class CreateJobDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public int CategoryId { get; set; }
    
    [Required]
    public int PosterId { get; set; }
    
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
    

    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
}

public class UpdateJobDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public int CategoryId { get; set; }
    
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Address { get; set; }
    
    [StringLength(20)]
    public string? PhoneNumber { get; set; }
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    [StringLength(500)]
    public string? Measurements { get; set; }
    
    public DateTime? Deadline { get; set; }
}

public class JobStatusDto
{
    public string Status { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class CategoryOptionDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentCategoryId { get; set; }
}