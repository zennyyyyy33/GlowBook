using GlowBook.Models;

namespace GlowBook.ViewModels;

public class CustomerDashboardViewModel
{
    public string FullName { get; set; } = string.Empty;

    public List<Appointment> Upcoming { get; set; } = new();

    public List<Appointment> Past { get; set; } = new();
}