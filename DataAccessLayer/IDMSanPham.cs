using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IDMSanPham
    {
        List<view_sanpham> HienThiDanhSachSP();
        List<view_sanpham> SearchTheoMaSP(string maSP);
        List<view_sanpham> SearchTheoTenSP(string tenSP);
        view_sanpham CellClick(string maSP);
        bool DeleteSP(string maSP);
        bool Update(sanpham sanPhamModels);
        bool Create(sanpham sanPhamModels);
    }
}
