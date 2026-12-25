using System.ComponentModel.DataAnnotations;

namespace PTPMQL_truongnoduyhung_2021050306.Models;

public class HocPhan
{
    public int Id { get; set; }

    [Required, StringLength(20), Display(Name = "Mã học phần")]
    public string MaHocPhan { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Tên học phần")]
    public string TenHocPhan { get; set; } = string.Empty;

    [Range(1, 10), Display(Name = "Số tín chỉ")]
    public int SoTinChi { get; set; }

    [StringLength(500), Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    public ICollection<DiemHocPhan> DiemHocPhans { get; set; } = new List<DiemHocPhan>();
    public ICollection<DangKyHocPhan> DangKyHocPhans { get; set; } = new List<DangKyHocPhan>();
    public ICollection<PhanCongHocPhan> PhanCongHocPhans { get; set; } = new List<PhanCongHocPhan>();
}
