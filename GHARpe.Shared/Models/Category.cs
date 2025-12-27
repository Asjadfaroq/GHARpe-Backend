using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.Models;

public class Category
{
    public int CategoryId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? ThumbnailUrl { get; set; }
    
    public int? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    
    // Navigation property for child categories
    public List<Category> ChildCategories { get; set; } = new();
}

public static class CategoryStatus
{
    public const bool Active = true;
    public const bool Inactive = false;
}