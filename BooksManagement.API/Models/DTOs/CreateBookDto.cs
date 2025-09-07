using System.ComponentModel.DataAnnotations;

namespace BooksManagement.API.Models.DTOs;

public class CreateBookDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;
    
    [MaxLength(13)]
    public string? ISBN { get; set; }
    
    public DateTime? PublishedDate { get; set; }
}