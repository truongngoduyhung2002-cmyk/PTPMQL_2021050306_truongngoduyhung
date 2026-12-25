using System.ComponentModel.DataAnnotations;

namespace PTPMQL_truongnoduyhung_2021050306.Models;

public class DiemHocPhan
{
    public int Id { get; set; }
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
    public int HocPhanId { get; set; }
    public HocPhan? HocPhan { get; set; }

    [Range(typeof(decimal), "0", "10")]
    [Display(Name = "Điểm chuyên cần")]
    public decimal DiemChuyenCan { get; set; }

    [Range(typeof(decimal), "0", "10")]
    [Display(Name = "Điểm thường xuyên")]
    public decimal DiemThuongXuyen { get; set; }

    [Range(typeof(decimal), "0", "10")]
    [Display(Name = "Điểm thi")]
    public decimal DiemThi { get; set; }

    public decimal DiemTongKet { get; set; }
    public string XepLoai { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
}
