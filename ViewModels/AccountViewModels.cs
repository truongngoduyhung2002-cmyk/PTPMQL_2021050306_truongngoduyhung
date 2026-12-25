using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Identity;

namespace PTPMQL_truongnoduyhung_2021050306.ViewModels;

public class CreateAccountViewModel
{
    [Required, StringLength(256), Display(Name = "Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256), Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(10), DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Required, Display(Name = "Vai trò")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Hồ sơ sinh viên")]
    public int? StudentId { get; set; }

    [Display(Name = "Hồ sơ giáo viên")]
    public int? TeacherId { get; set; }

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Students { get; set; } = [];

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Teachers { get; set; } = [];
}

public class EditAccountViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, StringLength(256), Display(Name = "Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256), Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public int? StudentId { get; set; }
    public int? TeacherId { get; set; }

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Students { get; set; } = [];

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Teachers { get; set; } = [];
}

public class ChangeAccountRoleViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public int? StudentId { get; set; }
    public int? TeacherId { get; set; }
}

public class StudentPortalViewModel
{
    public Models.SinhVien Student { get; init; } = null!;
    public IReadOnlyList<Models.DiemHocPhan> Grades { get; init; } = [];
    public decimal AverageGrade { get; init; }
}

public class TeacherAssignmentViewModel
{
    [Required]
    public int TeacherId { get; set; }

    public List<int> CourseIds { get; set; } = [];

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Courses { get; set; } = [];
}

public class AccountRowViewModel
{
    public IdentityUser User { get; init; } = null!;
    public string Role { get; init; } = string.Empty;
    public bool IsLocked { get; init; }
}

public class TeacherHomeViewModel
{
    public Models.GiangVien Teacher { get; init; } = null!;
    public IReadOnlyList<Models.HocPhan> Courses { get; init; } = [];
    public int EnrolledStudents { get; init; }
}

public class EnrollmentInputViewModel
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Students { get; set; } = [];

    [ValidateNever]
    public IReadOnlyList<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Courses { get; set; } = [];
}

public class GradeInputViewModel
{
    [Required]
    public int SinhVienId { get; set; }

    [Required]
    public int HocPhanId { get; set; }

    [Range(typeof(decimal), "0", "10")]
    public decimal DiemChuyenCan { get; set; }

    [Range(typeof(decimal), "0", "10")]
    public decimal DiemThuongXuyen { get; set; }

    [Range(typeof(decimal), "0", "10")]
    public decimal DiemThi { get; set; }
}
