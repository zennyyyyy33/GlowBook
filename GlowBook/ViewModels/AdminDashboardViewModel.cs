using GlowBook.Models;

namespace GlowBook.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalAppointments { get; set; }
    public int PendingAppointments { get; set; }
    public int ConfirmedAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public int TotalCustomers { get; set; }
    public int ActiveServices { get; set; }

    public List<Appointment> RecentAppointments { get; set; } = new();
}