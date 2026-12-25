using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PTPMQL_truongnoduyhung_2021050306.Models;

public class SinhVien
{
    public int Id { get; set; }

    [Required, RegularExpression(@"^\d{10}$")]
    [Display(Name = "Mã sinh viên")]
    public string MaSinhVien { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Họ tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required, DataType(DataType.Date), Display(Name = "Ngày sinh")]
    public DateOnly NgaySinh { get; set; }

    [Required, StringLength(10), Display(Name = "Giới tính")]
    public string GioiTinh { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20), Display(Name = "Số điện thoại")]
    public string SoDienThoai { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Lớp")]
    public string Lop { get; set; } = string.Empty;

    [StringLength(100), Display(Name = "Ngành học")]
    public string? NganhHoc { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Ngày nhập học")]
    public DateOnly NgayNhapHoc { get; set; }

    public string? IdentityUserId { get; set; }
    public IdentityUser? IdentityUser { get; set; }
    public ICollection<DiemHocPhan> DiemHocPhans { get; set; } = new List<DiemHocPhan>();
    public ICollection<DangKyHocPhan> DangKyHocPhans { get; set; } = new List<DangKyHocPhan>();
}
