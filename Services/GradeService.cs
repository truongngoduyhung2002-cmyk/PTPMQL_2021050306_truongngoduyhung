using PTPMQL_truongnoduyhung_2021050306.Models;

namespace PTPMQL_truongnoduyhung_2021050306.Services;

public class GradeService : IGradeService
{
    public void Recalculate(DiemHocPhan grade)
    {
        grade.DiemTongKet = Math.Round(
            grade.DiemChuyenCan * 0.1m +
            grade.DiemThuongXuyen * 0.3m +
            grade.DiemThi * 0.6m, 2);
        grade.XepLoai = grade.DiemTongKet switch
        {
            >= 8.5m => "Giỏi",
            >= 7m => "Khá",
            >= 5m => "Trung bình",
            _ => "Yếu"
        };
        grade.TrangThai = grade.DiemTongKet >= 5m ? "Đạt" : "Không đạt";
    }
}
