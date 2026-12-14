using System.ComponentModel.DataAnnotations;

namespace GlowBook.Models;

public class Appointment
{
    public int AppointmentId { get; set; }

    // Link to the customer who booked
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    // Link to the booked service
    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    [StringLength(500)]
    public string? CustomerNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}