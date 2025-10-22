using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessAcessLayer;
namespace GUI
{
    public partial class frmDangNhap : Form
    {
        public static bool trangThaiDangNhap = false;
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {
            txtTenTaiKhoan.Text = "dong";
            txtMatKhau.Text = "123";
        }

        private void lblDangNhap_Click(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = txtTenTaiKhoan.Text;
            string matKhau = txtMatKhau.Text;

            if (XuLyDanhMucNhanVien.danhNhap(tenTaiKhoan, matKhau))
            {
                frmTrangChu f = (frmTrangChu)this.MdiParent;
                f.trangThaiDangNhap = true;
                f.thongTinDangNhap = XuLyDanhMucNhanVien.layThongTinDangNhap(tenTaiKhoan);
                f.kiemTraDangNhap();
                this.Close();
                return;
            }
            else
            {
                MessageBox.Show("Tên tài khoản hoặc mật khẩu bị sai!");
            }
        }

        private void chkHienThiMK7_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienThiMK7.Checked)
            {
                txtMatKhau.PasswordChar = (char)0;
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
            }
        }
    }
}
