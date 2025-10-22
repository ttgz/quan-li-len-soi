using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Model;
using BusinessAcessLayer;
namespace GUI
{
    public partial class frmTrangChu : Form
    {
        public frmTrangChu()
        {
            InitializeComponent();
        }
        public nhanvien thongTinDangNhap = new nhanvien();
        public bool trangThaiDangNhap = frmDangNhap.trangThaiDangNhap;
  
 

        private void FrmTrangChu_Load(object sender, EventArgs e)
        {
            kiemTraDangNhap();
            frmDangNhap f = new frmDangNhap();
            f.MdiParent = this;
            f.Dock = DockStyle.Fill;
            f.Show();
        }

        public void kiemTraDangNhap()
        {
            if (trangThaiDangNhap == false)
            {
                mnuDanhSach.Enabled = false;
            }
            else
            {
                lblThongTinDangNhap.Text = "Nhân Viên : " + thongTinDangNhap.ten_nv;
                btnDangNhap.Text = "Đăng Xuất";
                mnuDanhSach.Enabled = true;
               
                if(thongTinDangNhap.chuc_vu == "nhân viên")
                    mniQuanLyNhanVien.Enabled = false;
                else
                    mniQuanLyNhanVien.Enabled = true;
                frmQuanLyLenSoi qlls = new frmQuanLyLenSoi();
                qlls.MdiParent = this;
                qlls.Dock = DockStyle.Fill;
                qlls.Show();
            }
        }
     
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            lblThongTinDangNhap.Text = "";
            btnDangNhap.Text = "Đăng Nhập";
            if (trangThaiDangNhap != false)
            {
                trangThaiDangNhap = false;
                kiemTraDangNhap();
            }
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
            }
            frmDangNhap f = new frmDangNhap();
            f.MdiParent = this;
            f.Dock = DockStyle.Fill;
            f.Show();
        }


        private void mniDanhMuc_Click(object sender, EventArgs e)
        {

        }

        private void mniQuanLyNhanVien_Click(object sender, EventArgs e)
        {
            frmQuanLyNhanVien frmQLNV = new frmQuanLyNhanVien();
            frmQLNV.MdiParent = this;
            frmQLNV.Dock = DockStyle.Fill;
            frmQLNV.Show();
        }

        private void mniQuanLyLenSoi_Click(object sender, EventArgs e)
        {
            frmQuanLyLenSoi frmQLLS = new frmQuanLyLenSoi();
            frmQLLS.MdiParent = this;
            frmQLLS.Dock = DockStyle.Fill;
            frmQLLS.Show();
        }

        private void mniQuanLyDonHang_Click(object sender, EventArgs e)
        {
            frmQuanLyDonHang frmQLDH = new frmQuanLyDonHang();
            frmQLDH.MdiParent = this;
            frmQLDH.Dock = DockStyle.Fill;
            frmQLDH.Show();
        }

        private void mniQuanLyKhachHang_Click(object sender, EventArgs e)
        {
            frmQuanLyKhachHang frmQLKH = new frmQuanLyKhachHang();
            frmQLKH.MdiParent = this;
            frmQLKH.Dock = DockStyle.Fill;
            frmQLKH.Show();
        }
    }
}
