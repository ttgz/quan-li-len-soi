using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace DataAccessLayer
{
    public class DMSanPham:IDMSanPham
    {
        sanpham sanphammodels = new sanpham();
        public List<view_sanpham> HienThiDanhSachSP()
        {
            using(quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
            {
                return dbo.view_sanpham.Where(x => x.tinh_trang == true).ToList();
            }
        }
        public List<view_sanpham> SearchTheoMaSP(string maSP)
        {
            using(quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
            {
                return dbo.view_sanpham.Where(x => x.ma_sp.Trim() == maSP.Trim()).ToList();
            }
        }
        public List<view_sanpham> SearchTheoTenSP(string tenSP)
        {
            using(quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
            {
                return dbo.view_sanpham.Where(x => x.ten_sp.Trim() == tenSP.Trim()).ToList(); 
            }
        }
        public view_sanpham CellClick(string maSP)
        {
            using(quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
            {
                return dbo.view_sanpham.Where(x => x.ma_sp == maSP).FirstOrDefault();
            }
        }
        public bool DeleteSP(string maSP)
        {
            try
            {
                using (quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
                {
                    sanphammodels = dbo.sanphams.Where(x => x.ma_sp == maSP).FirstOrDefault();
                    sanphammodels.tinh_trang = false;
                    dbo.Entry(sanphammodels).State = EntityState.Modified;
                    dbo.SaveChanges();
                    return true;
                }
            }catch (Exception err) 
            { return false; }
        }
        public bool Update(sanpham sanPhamModels)
        {
            try
            {
                using (quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
                {
                    dbo.Entry(sanPhamModels).State = EntityState.Modified;
                    dbo.SaveChanges();
                    return true;
                }
            }
            catch (Exception err)
            { return false; }
        }
        public bool Create(sanpham sanPhamModels)
        {
            try
            {
                using (quan_ly_len_soiEntities dbo = new quan_ly_len_soiEntities())
                {
                    dbo.sanphams.Add(sanPhamModels);
                    dbo.SaveChanges();
                    return true;
                }
            }
            catch (Exception err)
            { return false; }
        }
    }
}
