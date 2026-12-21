using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Reports")]
public class AdminReportsController : Controller
{
    private readonly IReportService _reports;

    public AdminReportsController(IReportService reports)
    {
        _reports = reports;
    }

    // GET: /Admin/Reports?fromDate=2026-12-01&toDate=2026-12-31
    [HttpGet("")]
    public async Task<IActionResult> Index(DateOnly? fromDate, DateOnly? toDate)
    {
        if (fromDate.HasValue && toDate.HasValue && toDate < fromDate)
        {
            ModelState.AddModelError(string.Empty, "The end date must be on or after the start date.");
            return View(new ReportViewModel { FromDate = fromDate, ToDate = toDate });
        }

        var model = await _reports.GetReportAsync(fromDate, toDate);
        return View(model);
    }
}