using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PTPMQL_truongnoduyhung_2021050306.Models;

public class GiangVien
{
    public int Id { get; set; }

    [Required, StringLength(20), Display(Name = "Mã giáo viên")]
    public string MaGiangVien { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Họ tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20), Display(Name = "Số điện thoại")]
    public string? SoDienThoai { get; set; }

    public string? IdentityUserId { get; set; }
    public IdentityUser? IdentityUser { get; set; }
    public ICollection<PhanCongHocPhan> PhanCongHocPhans { get; set; } = new List<PhanCongHocPhan>();
}
