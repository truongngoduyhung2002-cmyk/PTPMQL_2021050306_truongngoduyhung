using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;
using PTPMQL_truongnoduyhung_2021050306.Services;
using PTPMQL_truongnoduyhung_2021050306.ViewModels;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.Teacher)]
public class DiemHocPhansController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IGradeService _gradeService;

    public DiemHocPhansController(ApplicationDbContext context, IGradeService gradeService)
    {
        _context = context;
        _gradeService = gradeService;
    }

    public async Task<IActionResult> Index(int? hocPhanId, string? search, string? lop, string? ketQua, string? xepLoai)
    {
        var query = _context.DiemHocPhans.AsNoTracking()
            .Include(x => x.SinhVien).Include(x => x.HocPhan).AsQueryable();
        var courses = await GetAllowedCourses();
        if (User.IsInRole(ApplicationRoles.Teacher))
        {
            var courseIds = courses.Select(x => x.Id).ToArray();
            query = query.Where(x => courseIds.Contains(x.HocPhanId));
        }
        if (hocPhanId.HasValue) query = query.Where(x => x.HocPhanId == hocPhanId.Value);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.SinhVien!.MaSinhVien.Contains(search) || x.SinhVien!.HoTen.Contains(search));
        if (!string.IsNullOrWhiteSpace(lop))
            query = query.Where(x => x.SinhVien!.Lop == lop);
        if (!string.IsNullOrWhiteSpace(ketQua))
            query = query.Where(x => x.TrangThai == ketQua);
        if (!string.IsNullOrWhiteSpace(xepLoai))
            query = query.Where(x => x.XepLoai == xepLoai);

        ViewBag.HocPhans = new SelectList(courses, "Id", "TenHocPhan", hocPhanId);
        ViewBag.Lops = await query.Select(x => x.SinhVien!.Lop).Distinct().OrderBy(x => x).ToListAsync();
        return View(await query.OrderBy(x => x.SinhVien!.MaSinhVien).ToListAsync());
    }

    public async Task<IActionResult> Create(int? hocPhanId)
    {
        await LoadSelects(hocPhanId);
        return View(new GradeInputViewModel { HocPhanId = hocPhanId ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GradeInputViewModel input)
    {
        if (!await CanManageCourse(input.HocPhanId)) return Forbid();
        if (!await _context.DangKyHocPhans.AnyAsync(x => x.SinhVienId == input.SinhVienId && x.HocPhanId == input.HocPhanId))
            ModelState.AddModelError(string.Empty, "Sinh viên chưa đăng ký học phần này.");
        if (await _context.DiemHocPhans.AnyAsync(x => x.SinhVienId == input.SinhVienId && x.HocPhanId == input.HocPhanId))
            ModelState.AddModelError(string.Empty, "Sinh viên đã có điểm cho học phần này.");
        if (!ModelState.IsValid)
        {
            await LoadSelects(input.HocPhanId);
            return View(input);
        }

        var grade = new DiemHocPhan
        {
            SinhVienId = input.SinhVienId,
            HocPhanId = input.HocPhanId,
            DiemChuyenCan = input.DiemChuyenCan,
            DiemThuongXuyen = input.DiemThuongXuyen,
            DiemThi = input.DiemThi
        };
        _gradeService.Recalculate(grade);
        _context.DiemHocPhans.Add(grade);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã nhập điểm.";
        return RedirectToAction(nameof(Index), new { hocPhanId = grade.HocPhanId });
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var grade = await _context.DiemHocPhans.FindAsync(id);
        if (grade == null) return NotFound();
        if (!await CanManageCourse(grade.HocPhanId)) return Forbid();
        await LoadSelects(grade.HocPhanId);
        return View(new GradeInputViewModel
        {
            SinhVienId = grade.SinhVienId,
            HocPhanId = grade.HocPhanId,
            DiemChuyenCan = grade.DiemChuyenCan,
            DiemThuongXuyen = grade.DiemThuongXuyen,
            DiemThi = grade.DiemThi
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GradeInputViewModel input)
    {
        var grade = await _context.DiemHocPhans.FindAsync(id);
        if (grade == null) return NotFound();
        if (!await CanManageCourse(grade.HocPhanId) || !await CanManageCourse(input.HocPhanId)) return Forbid();
        if (!await _context.DangKyHocPhans.AnyAsync(x => x.SinhVienId == input.SinhVienId && x.HocPhanId == input.HocPhanId))
            ModelState.AddModelError(string.Empty, "Sinh viên chưa đăng ký học phần này.");
        if (await _context.DiemHocPhans.AnyAsync(x => x.Id != id && x.SinhVienId == input.SinhVienId && x.HocPhanId == input.HocPhanId))
            ModelState.AddModelError(string.Empty, "Sinh viên đã có điểm cho học phần này.");
        if (!ModelState.IsValid)
        {
            await LoadSelects(input.HocPhanId);
            return View(input);
        }

        grade.SinhVienId = input.SinhVienId;
        grade.HocPhanId = input.HocPhanId;
        grade.DiemChuyenCan = input.DiemChuyenCan;
        grade.DiemThuongXuyen = input.DiemThuongXuyen;
        grade.DiemThi = input.DiemThi;
        _gradeService.Recalculate(grade);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật điểm.";
        return RedirectToAction(nameof(Index), new { hocPhanId = grade.HocPhanId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var grade = await _context.DiemHocPhans.FindAsync(id);
        if (grade == null) return NotFound();
        if (!await CanManageCourse(grade.HocPhanId)) return Forbid();
        var courseId = grade.HocPhanId;
        _context.DiemHocPhans.Remove(grade);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa điểm.";
        return RedirectToAction(nameof(Index), new { hocPhanId = courseId });
    }

    private async Task<bool> CanManageCourse(int courseId)
    {
        if (User.IsInRole(ApplicationRoles.Admin))
            return await _context.HocPhans.AnyAsync(x => x.Id == courseId);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return userId != null && await _context.PhanCongHocPhans
            .AnyAsync(x => x.HocPhanId == courseId && x.GiangVien!.IdentityUserId == userId);
    }

    private async Task<List<HocPhan>> GetAllowedCourses()
    {
        var query = _context.HocPhans.AsNoTracking().AsQueryable();
        if (User.IsInRole(ApplicationRoles.Teacher))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            query = query.Where(x => x.PhanCongHocPhans.Any(a => a.GiangVien!.IdentityUserId == userId));
        }
        return await query.OrderByDescending(x => x.TenHocPhan == "Tin học").ThenBy(x => x.TenHocPhan).ToListAsync();
    }

    private async Task LoadSelects(int? courseId)
    {
        var courses = await GetAllowedCourses();
        ViewBag.HocPhans = new SelectList(courses, "Id", "TenHocPhan", courseId);
        var students = courseId.HasValue
            ? await _context.DangKyHocPhans.AsNoTracking().Where(x => x.HocPhanId == courseId)
                .Select(x => x.SinhVien!).OrderBy(x => x.MaSinhVien).ToListAsync()
            : [];
        ViewBag.SinhViens = new SelectList(students, "Id", "HoTen");
    }
}
