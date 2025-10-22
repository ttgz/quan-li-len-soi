using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using System.Data.Entity;
using Model;
namespace DataAccessLayer
{
    public class DMKhachHang : IDMKhachHang
    {
        public List<view_khachhang> layDanhSachKhachHang()
        {
            using (quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.view_khachhang.ToList();
            }
        }

        public khachhang layThongTinKhachHangTuMaKhachHang(string maKhachHang)
        {
            using (quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.khachhangs.Where(s => s.ma_kh == maKhachHang).FirstOrDefault();
            }
        }

        public bool themKhachHang(khachhang kh)
        {
            using (quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                try
                {
                    db.khachhangs.Add(kh);
                    db.SaveChanges();
                    return true;
                }
                catch (Exception err)
                {
                    return false;
                }
            }
        }
        public bool capNhatThongTinKhachHang(khachhang kh)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                try
                {
                    db.Entry(kh).State = EntityState.Modified;
                    db.SaveChanges();
                    return true;
                }catch(Exception err)
                {
                    return false;
                }
            }
        }
        public List<view_khachhang> timKiemKhachHangTheoMa(string maKhachHang)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.view_khachhang.SqlQuery(@"select * from view_khachhang where ma_kh like N'%" + maKhachHang + "%'").ToList();
            }
        }
        public List<view_khachhang> timKiemKhachHangTheoTen(string tenKhachHang)
        {
            using(quan_ly_len_soiEntities db = new quan_ly_len_soiEntities())
            {
                return db.view_khachhang.SqlQuery(@"select * from view_khachhang where ten_kh like N'%" + tenKhachHang + "%'").ToList();
            }
        }
    }
}
