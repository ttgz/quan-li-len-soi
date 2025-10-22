using DataAccessLayer;
using Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAcessLayer
{
    public static class XuLySanPham
    {
        static IDMSanPham dmSanPham;
        static XuLySanPham()
        {
            dmSanPham = new DMSanPham();
        }
        public static List<view_sanpham> HienThiDanhSachSP()
        {
            return dmSanPham.HienThiDanhSachSP();
        }
        public static view_sanpham CellClick(string maSP)
        {
            return dmSanPham.CellClick(maSP);
        }
        public static bool DeleteSP(string maSP)
        {
            return dmSanPham.DeleteSP(maSP);
        }
        public static bool Update(sanpham sanPhamModels)
        {
            return dmSanPham.Update(sanPhamModels);
        }
        public static bool Create(sanpham sanPhamModels)
        {
            return dmSanPham.Create(sanPhamModels);
        }
        public static List<view_sanpham> search(string tuKhoa, string keyWords)
        {
            if (tuKhoa == "Tên sản phẩm")
            {
                return dmSanPham.searchTheoTen(keyWords);
            }
            else if(tuKhoa == "Mã sản phẩm")
                return dmSanPham.searchTheoMa(keyWords);
            return null;
        }
    }
}
