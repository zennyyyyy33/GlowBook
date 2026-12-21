using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Customers")]
public class AdminCustomersController : Controller
{
    private readonly ICustomerManagementService _customers;

    public AdminCustomersController(ICustomerManagementService customers)
    {
        _customers = customers;
    }

    // GET: /Admin/Customers?search=zen
    [HttpGet("")]
    public async Task<IActionResult> Index(string? search)
    {
        var model = new CustomerListViewModel
        {
            Search = search,
            Customers = await _customers.GetCustomersAsync(search)
        };

        return View(model);
    }

    // GET: /Admin/Customers/Details/abc-123
    [HttpGet("Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var model = await _customers.GetDetailsAsync(id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }
}