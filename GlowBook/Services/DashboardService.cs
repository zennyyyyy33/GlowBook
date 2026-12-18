using GlowBook.Data;
using GlowBook.Models;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Services;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
}

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Service)
            .Include(a => a.User)
            .ToListAsync();

        var activeServices = await _context.Services.CountAsync(s => s.IsActive);

        // Count customers by role, so the admin account isn't included
        var customers = await _userManager.GetUsersInRoleAsync(Roles.Customer);
        var totalCustomers = customers.Count;

        return new AdminDashboardViewModel
        {
            TotalAppointments = appointments.Count,
            PendingAppointments = appointments.Count(a => a.Status == AppointmentStatus.Pending),
            ConfirmedAppointments = appointments.Count(a => a.Status == AppointmentStatus.Confirmed),
            CompletedAppointments = appointments.Count(a => a.Status == AppointmentStatus.Completed),
            TotalCustomers = totalCustomers,
            ActiveServices = activeServices,
            RecentAppointments = appointments
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .ToList()
        };
    }
}