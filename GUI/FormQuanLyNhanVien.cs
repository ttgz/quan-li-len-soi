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
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
        }

        private void grpTKDG4_Enter(object sender, EventArgs e)
        {

        }

        private void FormQuanLyNhanVien_Load(object sender, EventArgs e)
        {
            hienThiDanhSachNhanVien(dgvDanhSachNhanVien);
            loadChucVu(cboChucVu);
            loadTimKiem(cboTimKiemNhanVien);
        }
        private void hienThiDanhSachNhanVien(DataGridView dgv)
        {
            dgv.DataSource = XuLyDanhMucNhanVien.layDanhSacchNhanVien();
        }

        private void dgvDanhSachNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDanhSachNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            nhanvien nv = new nhanvien();
            string maNv = dgvDanhSachNhanVien.CurrentRow.Cells[0].Value.ToString();
            nv = XuLyDanhMucNhanVien.layThongTinNhanVien(maNv);
            txtMaNhanVien.Text = nv.ma_nv;
            txtTenNhanVien.Text = nv.ten_nv;
            if (nv.gioi_tinh == "Nam")
                radNam.Checked = true;
            else
                radNu.Checked = true;
            txtTenTaiKhoan.Text = nv.ten_tk;
            txtMatKhau.Text = nv.mat_khau;
            txtSoDienThoai.Text = nv.so_dien_thoai;
            txtDiaChi.Text = nv.dia_chi;
            dtpNgaySinh.Value = DateTime.Parse(nv.ngay_sinh.ToString());
            cboChucVu.SelectedItem = nv.chuc_vu;
        }
        private void loadChucVu(ComboBox cbo)
        {
            cbo.Items.Add("nhân viên");
            cbo.Items.Add("quản lý");
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            txtMaNhanVien.Text = "";
            txtTenNhanVien.Text = "";
            
            txtTenTaiKhoan.Text = "";
            txtMatKhau.Text = "";
            txtSoDienThoai.Text = "";
            txtDiaChi.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            nhanvien nv = new nhanvien();
            nv.ma_nv = txtMaNhanVien.Text;
            nv.ten_nv = txtTenNhanVien.Text;
            nv.gioi_tinh = (radNam.Checked) ? radNam.Text : radNu.Text;
            nv.ngay_sinh = DateTime.Parse(dtpNgaySinh.Value.ToShortDateString());
            nv.so_dien_thoai = txtSoDienThoai.Text;
            nv.dia_chi = txtDiaChi.Text;
            nv.ten_tk = txtTenTaiKhoan.Text;
            nv.mat_khau = txtMatKhau.Text;
            nv.chuc_vu = cboChucVu.Text;
            nv.tinh_trang = true;
            if (XuLyDanhMucNhanVien.themNhanVien(nv) == false)
            {
                MessageBox.Show("Thêm không thành công!");
            }
            else
            {
                MessageBox.Show("Thêm nhân viên thành công!");
                hienThiDanhSachNhanVien(dgvDanhSachNhanVien);
            }
        }

        private void btnXoaNhanVien_Click(object sender, EventArgs e)
        {
            nhanvien nv = new nhanvien();
            nv.ma_nv = txtMaNhanVien.Text;
            nv.ten_nv = txtTenNhanVien.Text;
            nv.gioi_tinh = (radNam.Checked) ? radNam.Text : radNu.Text;
            nv.ngay_sinh = DateTime.Parse(dtpNgaySinh.Value.ToShortDateString());
            nv.so_dien_thoai = txtSoDienThoai.Text;
            nv.dia_chi = txtDiaChi.Text;
            nv.ten_tk = txtTenTaiKhoan.Text;
            nv.mat_khau = txtMatKhau.Text;
            nv.chuc_vu = cboChucVu.Text;
            nv.tinh_trang = false;
            if (XuLyDanhMucNhanVien.xoaNhanVien(nv) == false)
            {
                MessageBox.Show("Xóa không thành công!");
            }
            else
            {
                MessageBox.Show("Đã xóa nhân viên thành công!");
                hienThiDanhSachNhanVien(dgvDanhSachNhanVien);
            }
        }

        private void btnSuaNhanVien_Click(object sender, EventArgs e)
        {
            nhanvien nv = new nhanvien();
            nv.ma_nv = txtMaNhanVien.Text;
            nv.ten_nv = txtTenNhanVien.Text;
            nv.gioi_tinh = (radNam.Checked) ? radNam.Text : radNu.Text;
            nv.ngay_sinh = DateTime.Parse(dtpNgaySinh.Value.ToShortDateString());
            nv.so_dien_thoai = txtSoDienThoai.Text;
            nv.dia_chi = txtDiaChi.Text;
            nv.ten_tk = txtTenTaiKhoan.Text;
            nv.mat_khau = txtMatKhau.Text;
            nv.chuc_vu = cboChucVu.Text;
            nv.tinh_trang = true;

            if (!XuLyDanhMucNhanVien.capNhatNhanVien(nv))
            {
                MessageBox.Show("Cập nhật không thành công!");
            }
            else
            {
                MessageBox.Show("Cập nhật thành công");
                hienThiDanhSachNhanVien(dgvDanhSachNhanVien);
            }
        }

        private void btnLoadDanhSach_Click(object sender, EventArgs e)
        {
            hienThiDanhSachNhanVien(dgvDanhSachNhanVien);
        }
        private void loadTimKiem(ComboBox cbo)
        {
            cbo.Items.Add("Mã nhân viên");
            cbo.Items.Add("Tên nhân viên");
            cbo.SelectedIndex = 0;
        }
        private void cboTimKiemNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTimKiemNhanVien_Click(object sender, EventArgs e)
        {
            string danhMuc = cboTimKiemNhanVien.Text;
            string tuKhoa = txtTimKiem.Text;

            dgvDanhSachNhanVien.DataSource = XuLyDanhMucNhanVien.timKiemNhanVien(danhMuc, tuKhoa);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            frmTrangChu f = new frmTrangChu();
            this.Close();
            frmQuanLyLenSoi qlls = new frmQuanLyLenSoi();
            qlls.MdiParent = f;
            qlls.Dock = DockStyle.Fill;
            qlls.Show();
        }
    }
}
