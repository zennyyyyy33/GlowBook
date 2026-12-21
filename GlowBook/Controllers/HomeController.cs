using System.Diagnostics;
using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

public class HomeController : Controller
{
    private readonly IBusinessHoursService _businessHours;
    private readonly IServiceManagementService _services;

    public HomeController(IBusinessHoursService businessHours, IServiceManagementService services)
    {
        _businessHours = businessHours;
        _services = services;
    }

    // GET: /  (landing page with a taste of the services)
    public async Task<IActionResult> Index()
    {
        var services = await _services.GetAllAsync();

        var model = new HomeViewModel
        {
            FeaturedServices = services.Where(s => s.IsActive).Take(3).ToList()
        };

        return View(model);
    }

    // GET: /Home/About
    public IActionResult About()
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