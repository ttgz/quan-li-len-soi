using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace DataAccessLayer
{
    public interface IDMNhanVien
    {
        bool dangNhap(string tenTaiKhoan, string matKhau);
        bool themNhanVien(nhanvien nv);
        bool capNhatNhanVien(nhanvien nv);
        bool xoaNhanVien(nhanvien nv);
        nhanvien layThongTinDangNhap(string tenTaiKhoan);
        nhanvien layThongTinNhanVienTuMaNhanVien(string maNhanVien);
        List<view_nhanvien> layDanhSachNhanVien();
        List<view_nhanvien> timKiemNhanVienTheoMa(string maNhanVien); 
        List<view_nhanvien> timKiemNhanVienTheoTen(string tenNhanVien); 
    }
}
