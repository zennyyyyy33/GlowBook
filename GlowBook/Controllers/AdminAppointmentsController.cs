using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Appointments")]
public class AdminAppointmentsController : Controller
{
    private readonly IAdminAppointmentService _adminAppointmentService;

    public AdminAppointmentsController(IAdminAppointmentService adminAppointmentService)
    {
        _adminAppointmentService = adminAppointmentService;
    }

    // GET: /Admin/Appointments
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var model = new AdminAppointmentsViewModel
        {
            Appointments = await _adminAppointmentService.GetAllAsync()
        };

        return View(model);
    }

    // POST: /Admin/Appointments/Status/5
    [HttpPost("Status/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status)
    {
        var result = await _adminAppointmentService.UpdateStatusAsync(id, status);

        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = $"Appointment marked as {status}.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }
}