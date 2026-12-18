using System.ComponentModel.DataAnnotations;

namespace GlowBook.ViewModels;

public class ServiceFormViewModel
{
    public int ServiceId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Please enter a price greater than 0.")]
    public decimal Price { get; set; }

    [Range(5, 480, ErrorMessage = "Duration must be between 5 and 480 minutes.")]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; }

    [StringLength(300), Url]
    [Display(Name = "Image URL (optional)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Active (customers can book it)")]
    public bool IsActive { get; set; } = true;
}