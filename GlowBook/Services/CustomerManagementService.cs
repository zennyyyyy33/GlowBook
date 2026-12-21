using GlowBook.Data;
using GlowBook.Models;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

public interface ICustomerManagementService
{
    Task<List<CustomerRowViewModel>> GetCustomersAsync(string? search);

    Task<CustomerDetailsViewModel?> GetDetailsAsync(string id);
}

public class CustomerManagementService : ICustomerManagementService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerManagementService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<List<CustomerRowViewModel>> GetCustomersAsync(string? search)
    {
        // Only people in the Customer role, so the admin account is never listed
        var customers = (await _userManager.GetUsersInRoleAsync(Roles.Customer)).ToList();

        // TODO (yours): if search has text, keep only customers whose FullName
        //   or Email contains it, ignoring upper/lower case.
        //   hint: follow the search filter you saw in AdminAppointmentService:
        //   Contains(term, StringComparison.OrdinalIgnoreCase)
        //   remember: customers = customers.Where(...).ToList();

        var appointments = await _context.Appointments.ToListAsync();

        return customers
            .Select(c =>
            {
                var mine = appointments.Where(a => a.UserId == c.Id).ToList();

                return new CustomerRowViewModel
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email ?? "",
                    PhoneNumber = c.PhoneNumber,
                    TotalBookings = mine.Count,
                    LastBookingDate = mine.Any() ? mine.Max(a => a.AppointmentDate) : (DateOnly?)null
                };
            })
            .OrderBy(r => r.FullName)
            .ToList();
    }

    public async Task<CustomerDetailsViewModel?> GetDetailsAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        // Treat "not a customer" exactly like "not found", so the admin
        // account can't be opened through this page
        if (user == null || !await _userManager.IsInRoleAsync(user, Roles.Customer))
        {
            return null;
        }

        var appointments = await _context.Appointments
            .Include(a => a.Service)
            .Where(a => a.UserId == id)
            .ToListAsync();

        return new CustomerDetailsViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber,
            Appointments = appointments
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.StartTime)
                .ToList()
        };
    }
}