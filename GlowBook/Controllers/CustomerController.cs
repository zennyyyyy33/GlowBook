using System.Security.Claims;
using GlowBook.Data;
using GlowBook.Models;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Customer)]
public class CustomerController : Controller
{
    private readonly ApplicationDbContext _context;

    public CustomerController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // The user ID comes from the login cookie, so customers only ever see their own bookings
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        var appointments = await _context.Appointments
            .Include(a => a.Service)
            .Where(a => a.UserId == userId)
            .ToListAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentTime = TimeOnly.FromDateTime(DateTime.Now);

        // Upcoming = still active (Pending or Confirmed) and not yet finished
        var upcoming = appointments
            .Where(a => (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed)
                     && (a.AppointmentDate > today
                         || (a.AppointmentDate == today && a.EndTime > currentTime)))
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.StartTime)
            .ToList();

        // Everything else is history
        var past = appointments
            .Except(upcoming)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenByDescending(a => a.StartTime)
            .ToList();

        var model = new CustomerDashboardViewModel
        {
            FullName = user?.FullName ?? "there",
            Upcoming = upcoming,
            Past = past
        };

        return View(model);
    }
}