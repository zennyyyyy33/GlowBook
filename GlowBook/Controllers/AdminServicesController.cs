using GlowBook.Models;
using GlowBook.Services;
using GlowBook.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Services")]
public class AdminServicesController : Controller
{
    private readonly IServiceManagementService _serviceManagement;

    public AdminServicesController(IServiceManagementService serviceManagement)
    {
        _serviceManagement = serviceManagement;
    }

    // GET: /Admin/Services
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var services = await _serviceManagement.GetAllAsync();
        return View(services);
    }

    // GET: /Admin/Services/Create
    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new ServiceFormViewModel());
    }

    // POST: /Admin/Services/Create
    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceFormViewModel model)
    {
        if (await _serviceManagement.NameExistsAsync(model.Name, 0))
        {
            ModelState.AddModelError(nameof(model.Name), "A service with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _serviceManagement.CreateAsync(model);

        TempData["SuccessMessage"] = $"Service \"{model.Name.Trim()}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Services/Edit/3
    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _serviceManagement.GetFormAsync(id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    // POST: /Admin/Services/Edit/3
    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ServiceFormViewModel model)
    {
        // The ID in the address is the one we trust
        model.ServiceId = id;

        if (await _serviceManagement.NameExistsAsync(model.Name, id))
        {
            ModelState.AddModelError(nameof(model.Name), "A service with this name already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await _serviceManagement.UpdateAsync(model);
        if (!updated)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = $"Service \"{model.Name.Trim()}\" was updated.";
        return RedirectToAction(nameof(Index));
    }
}