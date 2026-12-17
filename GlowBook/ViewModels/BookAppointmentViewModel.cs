using System.ComponentModel.DataAnnotations;
using GlowBook.Models;

namespace GlowBook.ViewModels;

public class BookAppointmentViewModel
{
    [Required(ErrorMessage = "Please choose a service.")]
    [Display(Name = "Service")]
    public int? ServiceId { get; set; }

    [Required(ErrorMessage = "Please choose a date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateOnly? AppointmentDate { get; set; }

    [Required(ErrorMessage = "Please choose a time.")]
    [Display(Name = "Time")]
    public TimeOnly? StartTime { get; set; }

    [StringLength(500)]
    [Display(Name = "Notes (optional)")]
    public string? CustomerNotes { get; set; }

    // Used only to fill the service dropdown
    public List<Service> Services { get; set; } = new();
}