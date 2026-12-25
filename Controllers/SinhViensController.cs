using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.Teacher)]
public class SinhViensController : Controller
{
    private readonly ApplicationDbContext _context;
    public SinhViensController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? search, string? lop)
    {
        var query = _context.SinhViens.AsNoTracking().AsQueryable();
        if (User.IsInRole(ApplicationRoles.Teacher))
        {
            var teacher = await _context.GiangViens.AsNoTracking().FirstOrDefaultAsync(x => x.IdentityUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            if (teacher == null) return Forbid();
            var assignedCourses = _context.PhanCongHocPhans.Where(x => x.GiangVienId == teacher.Id).Select(x => x.HocPhanId);
            var visibleStudents = _context.DangKyHocPhans.Where(x => assignedCourses.Contains(x.HocPhanId)).Select(x => x.SinhVienId);
            query = query.Where(x => visibleStudents.Contains(x.Id));
        }
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.MaSinhVien.Contains(search) || x.HoTen.Contains(search));
        if (!string.IsNullOrWhiteSpace(lop))
            query = query.Where(x => x.Lop == lop);
        ViewBag.Lops = await query.Select(x => x.Lop).Distinct().OrderBy(x => x).ToListAsync();
        return View(await query.OrderBy(x => x.MaSinhVien).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var query = _context.SinhViens.Include(x => x.DiemHocPhans).ThenInclude(x => x.HocPhan).AsQueryable();
        if (User.IsInRole(ApplicationRoles.Teacher))
        {
            var teacherId = await _context.GiangViens.Where(x => x.IdentityUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value).Select(x => (int?)x.Id).FirstOrDefaultAsync();
            if (teacherId == null) return Forbid();
            var courses = _context.PhanCongHocPhans.Where(x => x.GiangVienId == teacherId).Select(x => x.HocPhanId);
            query = query.Where(x => x.DangKyHocPhans.Any(e => courses.Contains(e.HocPhanId)));
        }
        var student = await query.FirstOrDefaultAsync(x => x.Id == id);
        return student == null ? NotFound() : View(student);
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public IActionResult Create() => View(new SinhVien
    {
        NgaySinh = DateOnly.FromDateTime(DateTime.Today),
        NgayNhapHoc = DateOnly.FromDateTime(DateTime.Today)
    });

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("MaSinhVien,HoTen,NgaySinh,GioiTinh,Email,SoDienThoai,Lop,NganhHoc,NgayNhapHoc")] SinhVien item)
    {
        await ValidateUniqueFields(item);
        if (!ModelState.IsValid) return View(item);
        _context.SinhViens.Add(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var student = await _context.SinhViens.FindAsync(id);
        return student == null ? NotFound() : View(student);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MaSinhVien,HoTen,NgaySinh,GioiTinh,Email,SoDienThoai,Lop,NganhHoc,NgayNhapHoc")] SinhVien input)
    {
        if (id != input.Id) return NotFound();
        var student = await _context.SinhViens.FindAsync(id);
        if (student == null) return NotFound();
        await ValidateUniqueFields(input, id);
        if (!ModelState.IsValid) return View(input);
        student.MaSinhVien = input.MaSinhVien;
        student.HoTen = input.HoTen;
        student.NgaySinh = input.NgaySinh;
        student.GioiTinh = input.GioiTinh;
        student.Email = input.Email;
        student.SoDienThoai = input.SoDienThoai;
        student.Lop = input.Lop;
        student.NganhHoc = input.NganhHoc;
        student.NgayNhapHoc = input.NgayNhapHoc;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var student = await _context.SinhViens.FindAsync(id);
        return student == null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.SinhViens.FindAsync(id);
        if (student == null) return NotFound();
        if (await _context.DiemHocPhans.AnyAsync(x => x.SinhVienId == id))
        {
            TempData["Error"] = "Không thể xóa sinh viên đã có điểm học phần.";
            return RedirectToAction(nameof(Index));
        }
        _context.SinhViens.Remove(student);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUniqueFields(SinhVien item, int? exceptId = null)
    {
        if (await _context.SinhViens.AnyAsync(x => x.MaSinhVien == item.MaSinhVien && x.Id != exceptId))
            ModelState.AddModelError(nameof(item.MaSinhVien), "Mã sinh viên đã tồn tại.");
        if (await _context.SinhViens.AnyAsync(x => x.Email == item.Email && x.Id != exceptId))
            ModelState.AddModelError(nameof(item.Email), "Email đã tồn tại.");
    }
}
