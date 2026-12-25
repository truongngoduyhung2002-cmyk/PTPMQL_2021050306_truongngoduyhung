using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

public class HomeController : Controller
{
    [Authorize]
    public IActionResult Index()
    {
        if (User.IsInRole(ApplicationRoles.Admin))
            return RedirectToAction("Index", "Admin");
        if (User.IsInRole(ApplicationRoles.Teacher))
            return RedirectToAction("Index", "GiangViens");
        if (User.IsInRole(ApplicationRoles.Student))
            return RedirectToAction("Index", "Student");
        return RedirectToAction(nameof(AccessDenied));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
