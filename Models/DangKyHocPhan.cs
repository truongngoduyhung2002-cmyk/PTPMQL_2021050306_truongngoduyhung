namespace PTPMQL_truongnoduyhung_2021050306.Models;

public class DangKyHocPhan
{
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
    public int HocPhanId { get; set; }
    public HocPhan? HocPhan { get; set; }
}
