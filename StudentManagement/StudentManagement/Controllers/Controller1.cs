using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Controllers;

public class Controller1 : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}