using GlowBook.Models;

namespace GlowBook.ViewModels;

public class AdminAppointmentsViewModel
{
    // The filter values the admin chose (they refill the form after searching)
    public string? Search { get; set; }
    public AppointmentStatus? Status { get; set; }
    public int? ServiceId { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }

    // The results, and the services list for the dropdown
    public List<Appointment> Appointments { get; set; } = new();
    public List<Service> Services { get; set; } = new();
}