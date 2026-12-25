using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Admin + "," + ApplicationRoles.Teacher)]
public class HocPhansController : Controller
{
    private readonly ApplicationDbContext _context;
    public HocPhansController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.HocPhans.AsNoTracking().AsQueryable();
        if (User.IsInRole(ApplicationRoles.Teacher))
        {
            var teacherId = await _context.GiangViens.Where(x => x.IdentityUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value).Select(x => (int?)x.Id).FirstOrDefaultAsync();
            if (teacherId == null) return Forbid();
            var assigned = _context.PhanCongHocPhans.Where(x => x.GiangVienId == teacherId).Select(x => x.HocPhanId);
            query = query.Where(x => assigned.Contains(x.Id));
        }
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.MaHocPhan.Contains(search) || x.TenHocPhan.Contains(search));
        return View(await query.OrderByDescending(x => x.TenHocPhan == "Tin học").ThenBy(x => x.TenHocPhan).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var query = _context.HocPhans.Include(x => x.DiemHocPhans).ThenInclude(x => x.SinhVien).AsQueryable();
        if (User.IsInRole(ApplicationRoles.Teacher))
        {
            var teacherId = await _context.GiangViens.Where(x => x.IdentityUserId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value).Select(x => (int?)x.Id).FirstOrDefaultAsync();
            if (teacherId == null) return Forbid();
            query = query.Where(x => x.PhanCongHocPhans.Any(a => a.GiangVienId == teacherId));
        }
        var course = await query.FirstOrDefaultAsync(x => x.Id == id);
        return course == null ? NotFound() : View(course);
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("MaHocPhan,TenHocPhan,SoTinChi,MoTa")] HocPhan item)
    {
        if (await _context.HocPhans.AnyAsync(x => x.MaHocPhan == item.MaHocPhan))
            ModelState.AddModelError(nameof(item.MaHocPhan), "Mã học phần đã tồn tại.");
        if (!ModelState.IsValid) return View(item);
        _context.HocPhans.Add(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm học phần.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.HocPhans.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MaHocPhan,TenHocPhan,SoTinChi,MoTa")] HocPhan input)
    {
        if (id != input.Id) return NotFound();
        var item = await _context.HocPhans.FindAsync(id);
        if (item == null) return NotFound();
        if (await _context.HocPhans.AnyAsync(x => x.MaHocPhan == input.MaHocPhan && x.Id != id))
            ModelState.AddModelError(nameof(input.MaHocPhan), "Mã học phần đã tồn tại.");
        if (!ModelState.IsValid) return View(input);
        item.MaHocPhan = input.MaHocPhan;
        item.TenHocPhan = input.TenHocPhan;
        item.SoTinChi = input.SoTinChi;
        item.MoTa = input.MoTa;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật học phần.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.HocPhans.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = ApplicationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.HocPhans.FindAsync(id);
        if (item == null) return NotFound();
        if (await _context.DiemHocPhans.AnyAsync(x => x.HocPhanId == id))
        {
            TempData["Error"] = "Không thể xóa học phần đã có điểm.";
            return RedirectToAction(nameof(Index));
        }
        _context.HocPhans.Remove(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa học phần.";
        return RedirectToAction(nameof(Index));
    }
}
