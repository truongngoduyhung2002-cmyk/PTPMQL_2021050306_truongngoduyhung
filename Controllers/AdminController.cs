using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Data;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;
using PTPMQL_truongnoduyhung_2021050306.ViewModels;

namespace PTPMQL_truongnoduyhung_2021050306.Controllers;

[Authorize(Roles = ApplicationRoles.Admin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(x => x.UserName).ToListAsync();
        var rows = new List<AccountRowViewModel>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
            rows.Add(new AccountRowViewModel
            {
                User = user,
                Role = string.Join(", ", roles),
                IsLocked = lockoutEnd.HasValue && lockoutEnd.Value > DateTimeOffset.UtcNow
            });
        }
        return View(rows);
    }

    public async Task<IActionResult> CreateAccount()
    {
        var model = new CreateAccountViewModel();
        await LoadProfiles(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAccount(CreateAccountViewModel model)
    {
        await ValidateProfileSelection(model);
        if (!ModelState.IsValid)
        {
            await LoadProfiles(model);
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var user = new IdentityUser
        {
            UserName = model.UserName.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            LockoutEnabled = true
        };
        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            AddIdentityErrors(createResult);
            await LoadProfiles(model);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!roleResult.Succeeded)
        {
            AddIdentityErrors(roleResult);
            await LoadProfiles(model);
            return View(model);
        }

        await LinkProfile(user.Id, model.Role, model.StudentId, model.TeacherId);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Đã tạo tài khoản và gán hồ sơ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(ChangeAccountRoleViewModel model)
    {
        if (!ApplicationRoles.All.Contains(model.Role) || model.Role == ApplicationRoles.Admin)
            ModelState.AddModelError(nameof(model.Role), "Không thể cấp role Admin từ màn hình này.");
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null) return NotFound();
        if (user.Id == _userManager.GetUserId(User))
            ModelState.AddModelError(string.Empty, "Không thể đổi role của chính tài khoản đang đăng nhập.");
        if (await _userManager.IsInRoleAsync(user, ApplicationRoles.Admin))
            ModelState.AddModelError(string.Empty, "Không thể thay đổi role của tài khoản Admin.");
        var createModel = new CreateAccountViewModel
        {
            Role = model.Role,
            StudentId = model.StudentId,
            TeacherId = model.TeacherId
        };
        await ValidateProfileSelection(createModel, user.Id);
        foreach (var error in ModelState.Values.SelectMany(x => x.Errors))
            ModelState.AddModelError(string.Empty, error.ErrorMessage);
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Thông tin role hoặc hồ sơ không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var currentRoles = await _userManager.GetRolesAsync(user);
        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles.Where(x => ApplicationRoles.All.Contains(x)));
        if (!removeResult.Succeeded)
        {
            AddIdentityErrors(removeResult);
            return RedirectToAction(nameof(Index));
        }
        var addResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!addResult.Succeeded)
        {
            AddIdentityErrors(addResult);
            return RedirectToAction(nameof(Index));
        }
        await LinkProfile(user.Id, model.Role, model.StudentId, model.TeacherId);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = "Đã cập nhật role và hồ sơ tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLockout(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();
        if (user.Id == _userManager.GetUserId(User) || await _userManager.IsInRoleAsync(user, ApplicationRoles.Admin))
        {
            TempData["Error"] = "Không thể khóa tài khoản Admin hoặc tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
        var result = lockoutEnd.HasValue && lockoutEnd.Value > DateTimeOffset.UtcNow
            ? await _userManager.SetLockoutEndDateAsync(user, null)
            : await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        if (!result.Succeeded) AddIdentityErrors(result);
        else TempData["Success"] = "Đã cập nhật trạng thái tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();
        if (user.Id == _userManager.GetUserId(User) || await _userManager.IsInRoleAsync(user, ApplicationRoles.Admin))
        {
            TempData["Error"] = "Không thể xóa tài khoản Admin hoặc tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded) AddIdentityErrors(result);
        else TempData["Success"] = "Đã xóa tài khoản; hồ sơ liên kết được giữ lại.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateProfileSelection(CreateAccountViewModel model, string? currentUserId = null)
    {
        if (!ApplicationRoles.All.Contains(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Role không hợp lệ.");
            return;
        }
        if (model.Role == ApplicationRoles.Student)
        {
            if (model.StudentId == null || model.TeacherId != null)
                ModelState.AddModelError(nameof(model.StudentId), "Tài khoản Student cần đúng một hồ sơ sinh viên.");
            else if (!await _context.SinhViens.AnyAsync(x => x.Id == model.StudentId && (x.IdentityUserId == null || x.IdentityUserId == currentUserId)))
                ModelState.AddModelError(nameof(model.StudentId), "Hồ sơ sinh viên không tồn tại hoặc đã được liên kết.");
        }
        else if (model.Role == ApplicationRoles.Teacher)
        {
            if (model.TeacherId == null || model.StudentId != null)
                ModelState.AddModelError(nameof(model.TeacherId), "Tài khoản Teacher cần đúng một hồ sơ giáo viên.");
            else if (!await _context.GiangViens.AnyAsync(x => x.Id == model.TeacherId && (x.IdentityUserId == null || x.IdentityUserId == currentUserId)))
                ModelState.AddModelError(nameof(model.TeacherId), "Hồ sơ giáo viên không tồn tại hoặc đã được liên kết.");
        }
        else if (model.StudentId != null || model.TeacherId != null)
        {
            ModelState.AddModelError(nameof(model.Role), "Tài khoản Admin không liên kết hồ sơ sinh viên/giáo viên.");
        }
    }

    private async Task LinkProfile(string userId, string role, int? studentId, int? teacherId)
    {
        var previousStudent = await _context.SinhViens.FirstOrDefaultAsync(x => x.IdentityUserId == userId);
        if (previousStudent != null) previousStudent.IdentityUserId = null;
        var previousTeacher = await _context.GiangViens.FirstOrDefaultAsync(x => x.IdentityUserId == userId);
        if (previousTeacher != null) previousTeacher.IdentityUserId = null;
        if (role == ApplicationRoles.Student && studentId.HasValue)
            (await _context.SinhViens.FindAsync(studentId.Value))!.IdentityUserId = userId;
        if (role == ApplicationRoles.Teacher && teacherId.HasValue)
            (await _context.GiangViens.FindAsync(teacherId.Value))!.IdentityUserId = userId;
    }

    private async Task LoadProfiles(CreateAccountViewModel model)
    {
        model.Students = await _context.SinhViens.AsNoTracking()
            .Where(x => x.IdentityUserId == null)
            .OrderBy(x => x.MaSinhVien)
            .Select(x => new SelectListItem($"{x.MaSinhVien} - {x.HoTen}", x.Id.ToString()))
            .ToListAsync();
        model.Teachers = await _context.GiangViens.AsNoTracking()
            .Where(x => x.IdentityUserId == null)
            .OrderBy(x => x.MaGiangVien)
            .Select(x => new SelectListItem($"{x.MaGiangVien} - {x.HoTen}", x.Id.ToString()))
            .ToListAsync();
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }
}
