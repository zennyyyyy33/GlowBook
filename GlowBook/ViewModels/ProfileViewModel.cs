using System.ComponentModel.DataAnnotations;

namespace GlowBook.ViewModels;

public class ProfileViewModel
{
    // Shown but never edited, so it isn't posted back. It is nullable on purpose:
    // a non-nullable string would be treated as "required" and fail validation
    public string? Email { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Phone]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }
}