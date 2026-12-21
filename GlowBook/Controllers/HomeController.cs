using System.Diagnostics;
using GlowBook.Models;
using GlowBook.Services;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IBusinessHoursService _businessHours;

    public HomeController(ILogger<HomeController> logger, IBusinessHoursService businessHours)
    {
        _logger = logger;
        _businessHours = businessHours;
    }

    public IActionResult Index()
    {
        return View();
    }

    // GET: /Home/Contact  (public page showing opening hours)
    public async Task<IActionResult> Contact()
    {
        var model = await _businessHours.GetAsync();
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}