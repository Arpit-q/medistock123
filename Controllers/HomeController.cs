using Microsoft.AspNetCore.Mvc;

namespace MedicalInventorySystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Medicine");
    public IActionResult Privacy() => View();
}
