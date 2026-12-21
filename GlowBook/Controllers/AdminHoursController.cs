using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Hours")]
public class AdminHoursController : Controller
{
    private readonly IBusinessHoursService _businessHours;

    public AdminHoursController(IBusinessHoursService businessHours)
    {
        _businessHours = businessHours;
    }

    // GET: /Admin/Hours
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View(await _businessHours.GetAsync());
    }

    // POST: /Admin/Hours
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(BusinessHoursViewModel model)
    {
        var result = await _businessHours.UpdateAsync(model);

        if (!result.Succeeded)
        {
            // Show the form again with what the admin typed, plus the error
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "The hours could not be saved.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Business hours were updated.";
        return RedirectToAction(nameof(Index));
    }
}