using GlowBook.Models;

namespace GlowBook.ViewModels;

// One row in the customers table
public class CustomerRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int TotalBookings { get; set; }
    public DateOnly? LastBookingDate { get; set; }
}

public class CustomerListViewModel
{
    public string? Search { get; set; }
    public List<CustomerRowViewModel> Customers { get; set; } = new();
}

public class CustomerDetailsViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public List<Appointment> Appointments { get; set; } = new();
}