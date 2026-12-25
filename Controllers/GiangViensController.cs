using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;
using PTPMQL_truongnoduyhung_2021050306.ViewModels;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.Teacher)]
public class GiangViensController : Controller
{
    private readonly ApplicationDbContext _context;
    public GiangViensController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(ApplicationRoles.Admin))
            return View(await _context.GiangViens.AsNoTracking().OrderBy(x => x.MaGiangVien).ToListAsync());

        var teacher = await _context.GiangViens.AsNoTracking()
            .Include(x => x.PhanCongHocPhans).ThenInclude(x => x.HocPhan)
            .FirstOrDefaultAsync(x => x.IdentityUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        if (teacher == null) return Forbid();
        ViewBag.AssignedStudents = await _context.DangKyHocPhans
            .Where(x => teacher.PhanCongHocPhans.Select(a => a.HocPhanId).Contains(x.HocPhanId))
            .Select(x => x.SinhVienId).Distinct().CountAsync();
        return View("Teaching", teacher);
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("MaGiangVien,HoTen,Email,SoDienThoai")] GiangVien teacher)
    {
        await ValidateUnique(teacher);
        if (!ModelState.IsValid) return View(teacher);
        _context.GiangViens.Add(teacher);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm hồ sơ giáo viên.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var teacher = await _context.GiangViens.FindAsync(id);
        return teacher == null ? NotFound() : View(teacher);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MaGiangVien,HoTen,Email,SoDienThoai")] GiangVien input)
    {
        if (id != input.Id) return NotFound();
        var teacher = await _context.GiangViens.FindAsync(id);
        if (teacher == null) return NotFound();
        await ValidateUnique(input, id);
        if (!ModelState.IsValid) return View(input);
        teacher.MaGiangVien = input.MaGiangVien;
        teacher.HoTen = input.HoTen;
        teacher.Email = input.Email;
        teacher.SoDienThoai = input.SoDienThoai;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật hồ sơ giáo viên.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Assign(int? id)
    {
        if (id == null) return NotFound();
        var teacher = await _context.GiangViens.Include(x => x.PhanCongHocPhans).FirstOrDefaultAsync(x => x.Id == id);
        if (teacher == null) return NotFound();
        var model = new TeacherAssignmentViewModel
        {
            TeacherId = teacher.Id,
            CourseIds = teacher.PhanCongHocPhans.Select(x => x.HocPhanId).ToList(),
            Courses = await _context.HocPhans.AsNoTracking().OrderBy(x => x.TenHocPhan)
                .Select(x => new SelectListItem(x.TenHocPhan, x.Id.ToString()))
                .ToListAsync()
        };
        ViewBag.TeacherName = teacher.HoTen;
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Assign(TeacherAssignmentViewModel model)
    {
        var teacher = await _context.GiangViens.Include(x => x.PhanCongHocPhans).FirstOrDefaultAsync(x => x.Id == model.TeacherId);
        if (teacher == null) return NotFound();
        var validCourseIds = await _context.HocPhans.Where(x => model.CourseIds.Contains(x.Id)).Select(x => x.Id).ToListAsync();
        if (validCourseIds.Count != model.CourseIds.Distinct().Count())
            ModelState.AddModelError(nameof(model.CourseIds), "Danh sách học phần không hợp lệ.");
        if (!ModelState.IsValid)
        {
            model.Courses = await _context.HocPhans.AsNoTracking().OrderBy(x => x.TenHocPhan)
                .Select(x => new SelectListItem(x.TenHocPhan, x.Id.ToString()))
                .ToListAsync();
            ViewBag.TeacherName = teacher.HoTen;
            return View(model);
        }
        _context.PhanCongHocPhans.RemoveRange(teacher.PhanCongHocPhans);
        foreach (var courseId in validCourseIds.Distinct())
            teacher.PhanCongHocPhans.Add(new PhanCongHocPhan { GiangVienId = teacher.Id, HocPhanId = courseId });
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật phân công học phần.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var teacher = await _context.GiangViens.FindAsync(id);
        if (teacher == null) return NotFound();
        if (teacher.IdentityUserId != null)
        {
            TempData["Error"] = "Hãy xóa hoặc gỡ liên kết tài khoản giáo viên trước.";
            return RedirectToAction(nameof(Index));
        }
        _context.GiangViens.Remove(teacher);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa hồ sơ giáo viên.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUnique(GiangVien teacher, int? exceptId = null)
    {
        if (await _context.GiangViens.AnyAsync(x => x.MaGiangVien == teacher.MaGiangVien && x.Id != exceptId))
            ModelState.AddModelError(nameof(teacher.MaGiangVien), "Mã giáo viên đã tồn tại.");
        if (await _context.GiangViens.AnyAsync(x => x.Email == teacher.Email && x.Id != exceptId))
            ModelState.AddModelError(nameof(teacher.Email), "Email đã tồn tại.");
    }
}
