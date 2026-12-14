using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GlowBook.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}