using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using Model;
namespace BusinessAcessLayer
{
    public static class XuLyDanhMucKhachHang
    {
        static IDMKhachHang dmKhachHang;
        static XuLyDanhMucKhachHang()
        {
            dmKhachHang = new DMKhachHang();
        }

        public static List<view_khachhang> layDanhSachKhachHang()
        {
            return dmKhachHang.layDanhSachKhachHang();
        }

        public static khachhang layThongTinKhachHangTuMaKhachHang(string maKhachHang)
        {
            return dmKhachHang.layThongTinKhachHangTuMaKhachHang(maKhachHang);
        }

        public static bool themKhachHang(khachhang kh)
        {
            return dmKhachHang.themKhachHang(kh);
        }
        
        public static bool capNhatThongTinKhachHang(khachhang kh)
        {
            return dmKhachHang.capNhatThongTinKhachHang(kh);
        }

        public static List<view_khachhang> timKiemKhachHang(string danhmuc, string tuKhoa)
        {
            if(danhmuc == "Mã khách hàng")
            {
                return dmKhachHang.timKiemKhachHangTheoMa(tuKhoa);
            }
            if(danhmuc == "Tên khách hàng")
            {
                return dmKhachHang.timKiemKhachHangTheoTen(tuKhoa);
            }
            return null;
        }
    }
}
