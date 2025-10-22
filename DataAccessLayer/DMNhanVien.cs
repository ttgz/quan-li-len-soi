using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Data.Entity;
namespace DataAccessLayer
{
    public class DMNhanVien: IDMNhanVien
    {
        public nhanvien layThongTinDangNhap(string tenTaiKhoan)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.nhanviens.Where(s => s.ten_tk == tenTaiKhoan).FirstOrDefault();
            }
        }
        public bool dangNhap(string tenTaiKhoan, string matKhau)
        {
           using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                if (db.nhanviens.Where(s => s.ten_tk == tenTaiKhoan && s.mat_khau == matKhau).Count() > 0)
                    return true;
            }
            return false;
        }

        public List<view_nhanvien> layDanhSachNhanVien()
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.view_nhanvien.Where(s => s.tinh_trang==true).ToList();
            }
        }
        public nhanvien layThongTinNhanVienTuMaNhanVien(string maNhanVien)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.nhanviens.Where(s => s.ma_nv == maNhanVien).FirstOrDefault();
            }
        }
        public bool themNhanVien(nhanvien nv)
        {
            using (quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                try
                {
                    db.nhanviens.Add(nv);
                    db.SaveChanges();
                    return true;
                }
                catch(Exception err)
                {
                    return false;
                }
                              
            }
           
        }
        public bool xoaNhanVien(nhanvien nv)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                try
                {
                    db.Entry(nv).State = EntityState.Modified;
                    db.SaveChanges();
                    return true;
                }catch(Exception err)
                {
                    return false;
                }
                              
            }
        }
        public bool capNhatNhanVien(nhanvien nv)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                try
                {
                    db.Entry(nv).State = EntityState.Modified;
                    db.SaveChanges();
                    return true;
                }
                catch
                {
                    return false;
                }
               
            }
        }

        public List<view_nhanvien> timKiemNhanVienTheoMa(string maNhanVien)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.view_nhanvien.SqlQuery(@"select * from view_nhanvien where ma_nv like N'%" + maNhanVien + "%'").ToList();
            }
        }
        public List<view_nhanvien> timKiemNhanVienTheoTen(string tenNhanVien)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.view_nhanvien.SqlQuery(@"select * from view_nhanvien where ten_nv like N'%"+ tenNhanVien +"%'").ToList();
            }
        }
    }
}
