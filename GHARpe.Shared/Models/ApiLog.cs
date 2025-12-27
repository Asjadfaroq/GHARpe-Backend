using System.ComponentModel.DataAnnotations;

namespace GHARpe.Shared.Models;

public class ApiLog
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string Endpoint { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(10)]
    public string Method { get; set; } = string.Empty;
    
    public string? RequestBody { get; set; }
    
    public string? ResponseBody { get; set; }
    
    public int StatusCode { get; set; }
    
    [MaxLength(100)]
    public string? User { get; set; }
    
    public DateTime Timestamp { get; set; }
    
    [MaxLength(45)]
    public string? IpAddress { get; set; }
}