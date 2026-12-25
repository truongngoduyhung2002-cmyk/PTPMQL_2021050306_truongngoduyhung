using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PTPMQL_truongnoduyhung_2021050306.Models;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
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
