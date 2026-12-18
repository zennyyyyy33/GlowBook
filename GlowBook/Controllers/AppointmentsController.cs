using System.Security.Claims;
using GlowBook.Data;
using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Customer)]
public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(
        ApplicationDbContext context,
        IAppointmentService appointmentService)
    {
        _context = context;
        _appointmentService = appointmentService;
    }

    // GET: /Appointments/Book  (shows the booking form)
    [HttpGet]
    public async Task<IActionResult> Book(int? serviceId)
    {
        var model = new BookAppointmentViewModel
        {
            ServiceId = serviceId,
            Services = await GetActiveServicesAsync()
        };

        return View(model);
    }

    // POST: /Appointments/Book  (saves the booking)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Services = await GetActiveServicesAsync();
            return View(model);
        }

        // The user ID comes from the login cookie, never from the form
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        var result = await _appointmentService.BookAsync(
            userId,
            model.ServiceId!.Value,
            model.AppointmentDate!.Value,
            model.StartTime!.Value,
            model.CustomerNotes);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "The booking could not be saved.");
            model.Services = await GetActiveServicesAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Your booking request has been received. It will be confirmed shortly.";
        return RedirectToAction("Index", "Customer");
    }

    // POST: /Appointments/Cancel/5  (cancels one of the customer's own bookings)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Challenge();
        }

        var result = await _appointmentService.CancelAsync(userId, id);

        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Your appointment has been cancelled.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToAction("Index", "Customer");
    }

    // GET: /Appointments/AvailableTimes?serviceId=1&date=2026-12-21
    // Called by JavaScript; returns the free start times as JSON
    [HttpGet]
    public async Task<IActionResult> AvailableTimes(int serviceId, DateOnly date)
    {
        var times = await _appointmentService.GetAvailableStartTimesAsync(serviceId, date);
        return Json(times.Select(t => t.ToString("HH:mm")));
    }

    private async Task<List<Service>> GetActiveServicesAsync()
    {
        return await _context.Services
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
}