using System.ComponentModel.DataAnnotations;

namespace LocalServicesApp.Shared;

public class ServiceProvider
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Location is required")]
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string Location { get; set; } = string.Empty;
    
    [Range(0.0, 5.0, ErrorMessage = "Rating must be between 0.0 and 5.0")]
    public double Rating { get; set; }
} 