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
using Model;
namespace GUI
{
    public partial class frmDoiMatKhau : Form
    {

        public nhanvien nv = new nhanvien();
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void chkXemMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkXemMatKhau.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
            }
        }

        private void chkMatKhauMoi_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMatKhauMoi.Checked)
            {
                txtMatKhauMoi.PasswordChar = '\0';
                txtXacNhanMatKhauMoi.PasswordChar = '\0';
            }
            else
            {
                txtMatKhauMoi.PasswordChar = '*';
                txtXacNhanMatKhauMoi.PasswordChar = '*';
            }
        }

        private void FormDoiMatKhau_Load(object sender, EventArgs e)
        {
            txtTenTaiKhoan.Text = nv.ten_tk;
           
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
            frmTrangChu f = new frmTrangChu();
            frmQuanLyLenSoi qlls = new frmQuanLyLenSoi();
            qlls.MdiParent = f;
            qlls.Dock = DockStyle.Fill;
            qlls.Show();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            nhanvien nvDoiMatKhau = new nhanvien();
            nvDoiMatKhau = nv;
            nvDoiMatKhau.mat_khau = txtMatKhau.Text;
            if (!XuLyDanhMucNhanVien.kiemTraMatKhauDung(nvDoiMatKhau))
            {
                MessageBox.Show("Sai mật khẩu cũ!");
            }
            else
            {
                if(txtMatKhauMoi.Text.Trim() == txtXacNhanMatKhauMoi.Text.Trim())
                {
                    nvDoiMatKhau.mat_khau = txtXacNhanMatKhauMoi.Text.Trim();
                    if (!XuLyDanhMucNhanVien.capNhatNhanVien(nvDoiMatKhau))
                    {
                        MessageBox.Show("Đổi không thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Đổi mật khẩu thành công!");
                    }
                }
                else
                {
                    MessageBox.Show("Mật khẩu không khớp!");
                }
            }
        }
    }
}
