using GlowBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlowBook.Controllers;

[Authorize(Roles = Roles.Customer)]
public class CustomerController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
