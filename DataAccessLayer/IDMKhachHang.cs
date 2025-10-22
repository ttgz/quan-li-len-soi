using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace DataAccessLayer
{
    public interface IDMKhachHang
    {
        List<view_khachhang> layDanhSachKhachHang();
        khachhang layThongTinKhachHangTuMaKhachHang(string maKhachHang);
        bool themKhachHang(khachhang kh);
        bool capNhatThongTinKhachHang(khachhang kh);

        List<view_khachhang> timKiemKhachHangTheoMa(string maKhachHang);
        List<view_khachhang> timKiemKhachHangTheoTen(string tenKhachHang);
    }
}
