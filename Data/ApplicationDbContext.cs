using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PTPMQL_truongnoduyhung_2021050306.Models;
using PTPMQL_truongnoduyhung_2021050306.Security;

namespace PTPMQL_truongnoduyhung_2021050306.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<HocPhan> HocPhans => Set<HocPhan>();
    public DbSet<DiemHocPhan> DiemHocPhans => Set<DiemHocPhan>();
    public DbSet<GiangVien> GiangViens => Set<GiangVien>();
    public DbSet<PhanCongHocPhan> PhanCongHocPhans => Set<PhanCongHocPhan>();
    public DbSet<DangKyHocPhan> DangKyHocPhans => Set<DangKyHocPhan>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<SinhVien>(entity =>
        {
            entity.ToTable("Students");
            entity.HasIndex(x => x.MaSinhVien).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.IdentityUserId).IsUnique();
            entity.HasOne(x => x.IdentityUser).WithOne().HasForeignKey<SinhVien>(x => x.IdentityUserId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<HocPhan>(entity =>
        {
            entity.ToTable("Courses");
            entity.HasIndex(x => x.MaHocPhan).IsUnique();
            entity.HasData(new HocPhan
            {
                Id = 1,
                MaHocPhan = "TINHOC",
                TenHocPhan = "Tin học",
                SoTinChi = 3,
                MoTa = "Học phần Tin học cơ sở"
            });
        });

        builder.Entity<DiemHocPhan>(entity =>
        {
            entity.ToTable("CourseGrades");
            entity.HasIndex(x => new { x.SinhVienId, x.HocPhanId }).IsUnique();
            entity.Property(x => x.DiemChuyenCan).HasPrecision(4, 2);
            entity.Property(x => x.DiemThuongXuyen).HasPrecision(4, 2);
            entity.Property(x => x.DiemThi).HasPrecision(4, 2);
            entity.Property(x => x.DiemTongKet).HasPrecision(4, 2);
            entity.HasOne(x => x.SinhVien).WithMany(x => x.DiemHocPhans).HasForeignKey(x => x.SinhVienId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.HocPhan).WithMany(x => x.DiemHocPhans).HasForeignKey(x => x.HocPhanId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<GiangVien>(entity =>
        {
            entity.ToTable("Teachers");
            entity.HasIndex(x => x.MaGiangVien).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.IdentityUserId).IsUnique();
            entity.HasOne(x => x.IdentityUser).WithOne().HasForeignKey<GiangVien>(x => x.IdentityUserId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<PhanCongHocPhan>(entity =>
        {
            entity.ToTable("TeacherCourses");
            entity.HasKey(x => new { x.GiangVienId, x.HocPhanId });
            entity.HasOne(x => x.GiangVien).WithMany(x => x.PhanCongHocPhans).HasForeignKey(x => x.GiangVienId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.HocPhan).WithMany(x => x.PhanCongHocPhans).HasForeignKey(x => x.HocPhanId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DangKyHocPhan>(entity =>
        {
            entity.ToTable("StudentCourses");
            entity.HasKey(x => new { x.SinhVienId, x.HocPhanId });
            entity.HasOne(x => x.SinhVien).WithMany(x => x.DangKyHocPhans).HasForeignKey(x => x.SinhVienId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.HocPhan).WithMany(x => x.DangKyHocPhans).HasForeignKey(x => x.HocPhanId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "admin-role", Name = ApplicationRoles.Admin, NormalizedName = "ADMIN", ConcurrencyStamp = "admin-role" },
            new IdentityRole { Id = "giangvien-role", Name = ApplicationRoles.Teacher, NormalizedName = "TEACHER", ConcurrencyStamp = "giangvien-role" },
            new IdentityRole { Id = "sinhvien-role", Name = ApplicationRoles.Student, NormalizedName = "STUDENT", ConcurrencyStamp = "sinhvien-role" });
    }
}
