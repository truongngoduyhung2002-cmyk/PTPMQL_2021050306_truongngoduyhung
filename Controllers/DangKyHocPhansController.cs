using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;
using PTPMQL_truongnoduyhung_2021050306.ViewModels;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Admin)]
public class DangKyHocPhansController : Controller
{
    private readonly ApplicationDbContext _context;
    public DangKyHocPhansController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.DangKyHocPhans.AsNoTracking()
            .Include(x => x.SinhVien).Include(x => x.HocPhan)
            .OrderBy(x => x.HocPhan!.TenHocPhan).ThenBy(x => x.SinhVien!.MaSinhVien)
            .ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        var model = new EnrollmentInputViewModel();
        await LoadLists(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EnrollmentInputViewModel model)
    {
        if (await _context.DangKyHocPhans.AnyAsync(x => x.SinhVienId == model.StudentId && x.HocPhanId == model.CourseId))
            ModelState.AddModelError(string.Empty, "Sinh viên đã đăng ký học phần này.");
        if (!ModelState.IsValid)
        {
            await LoadLists(model);
            return View(model);
        }
        _context.DangKyHocPhans.Add(new DangKyHocPhan { SinhVienId = model.StudentId, HocPhanId = model.CourseId });
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã đăng ký học phần cho sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int studentId, int courseId)
    {
        var enrollment = await _context.DangKyHocPhans.FindAsync(studentId, courseId);
        if (enrollment == null) return NotFound();
        if (await _context.DiemHocPhans.AnyAsync(x => x.SinhVienId == studentId && x.HocPhanId == courseId))
        {
            TempData["Error"] = "Không thể hủy đăng ký khi học phần đã có điểm.";
            return RedirectToAction(nameof(Index));
        }
        _context.DangKyHocPhans.Remove(enrollment);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã hủy đăng ký học phần.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLists(EnrollmentInputViewModel model)
    {
        model.Students = await _context.SinhViens.AsNoTracking().OrderBy(x => x.MaSinhVien)
            .Select(x => new SelectListItem($"{x.MaSinhVien} - {x.HoTen}", x.Id.ToString())).ToListAsync();
        model.Courses = await _context.HocPhans.AsNoTracking().OrderByDescending(x => x.TenHocPhan == "Tin học").ThenBy(x => x.TenHocPhan)
            .Select(x => new SelectListItem(x.TenHocPhan, x.Id.ToString())).ToListAsync();
    }
}
