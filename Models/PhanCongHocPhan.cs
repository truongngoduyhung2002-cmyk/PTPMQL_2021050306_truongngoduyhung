namespace PTPMQL_truongnoduyhung_2021050306.Models;

public class PhanCongHocPhan
{
    public int GiangVienId { get; set; }
    public GiangVien? GiangVien { get; set; }
    public int HocPhanId { get; set; }
    public HocPhan? HocPhan { get; set; }
}
