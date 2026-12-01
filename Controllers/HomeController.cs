using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ExerciciosPadraoMVC.Models;

namespace ExerciciosPadraoMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
