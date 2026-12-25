using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Security;
using PTPMQL_truongnoduyhung_2021050306.ViewModels;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Student)]
public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;
    public StudentController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.SinhViens.AsNoTracking()
            .Include(x => x.DiemHocPhans).ThenInclude(x => x.HocPhan)
            .Include(x => x.DangKyHocPhans).ThenInclude(x => x.HocPhan)
            .FirstOrDefaultAsync(x => x.IdentityUserId == userId);
        if (student == null) return Forbid();
        var grades = student.DiemHocPhans.OrderBy(x => x.HocPhan!.TenHocPhan).ToList();
        return View(new StudentPortalViewModel
        {
            Student = student,
            Grades = grades,
            AverageGrade = grades.Count == 0 ? 0 : Math.Round(grades.Average(x => x.DiemTongKet), 2)
        });
    }
}
