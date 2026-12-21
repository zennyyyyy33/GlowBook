using GlowBook.Models;

namespace GlowBook.ViewModels;

public class CustomerRowViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int TotalBookings { get; set; }
}

public class AdminCustomersViewModel
{
    public string? Search { get; set; }
    public List<CustomerRowViewModel> Customers { get; set; } = new();
}

public class CustomerDetailsViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public List<Appointment> Appointments { get; set; } = new();
}