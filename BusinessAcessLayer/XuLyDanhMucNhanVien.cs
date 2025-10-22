using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using Model;
namespace BusinessAcessLayer
{
    public static class XuLyDanhMucNhanVien
    {
        static IDMNhanVien dmNhanVien;
        static XuLyDanhMucNhanVien()
        {
            dmNhanVien = new DMNhanVien();
        }
        public static bool danhNhap(string tenTaiKhoan, string matKhau)
        {
            return dmNhanVien.dangNhap(tenTaiKhoan, matKhau);
        }
        public static nhanvien layThongTinDangNhap(string tenTaiKhoan)
        {
            return dmNhanVien.layThongTinDangNhap(tenTaiKhoan);
        }

        public static List<view_nhanvien> layDanhSacchNhanVien()
        {
            return dmNhanVien.layDanhSachNhanVien();
        }
        public static nhanvien layThongTinNhanVien(string maNhanVien)
        {
            return dmNhanVien.layThongTinNhanVienTuMaNhanVien(maNhanVien);
        }
        public static bool themNhanVien(nhanvien nv)
        {
            if (nv.ma_nv.Length > 10 || nv.so_dien_thoai.Length > 10 || nv.ma_nv.Length > 10 || nv.ma_nv == "" || nv.ten_nv =="" || nv.ten_tk=="")
            {
                return false;
            }
            else
            {
                return dmNhanVien.themNhanVien(nv);
            }
        } 
        public static bool xoaNhanVien(nhanvien nv)
        {
            return dmNhanVien.xoaNhanVien(nv);
        }
        public static bool capNhatNhanVien(nhanvien nv)
        {
            return dmNhanVien.capNhatNhanVien(nv);
        }
        public static List<view_nhanvien> timKiemNhanVien(string danhmuc, string tuKhoa)
        {
            if(danhmuc=="Mã nhân viên")
            {
                return dmNhanVien.timKiemNhanVienTheoMa(tuKhoa);
            }
            if(danhmuc == "Tên nhân viên")
            {
                return dmNhanVien.timKiemNhanVienTheoTen(tuKhoa);
            }
            return null;
        }
    }
}
