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
    public partial class frmQuanLyKhachHang : Form
    {
        public frmQuanLyKhachHang()
        {
            InitializeComponent();
        }

        private void frmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            hienThiDanhSachKhachHang(dgvDanhSachKhachHang);
            hienThiDanhMucTimKiem(cboTimKiemKhachHang);
        }
        private void hienThiDanhSachKhachHang(DataGridView dgv)
        {
            dgv.DataSource = XuLyDanhMucKhachHang.layDanhSachKhachHang();
        }
        private void hienThiDanhMucTimKiem(ComboBox cbo)
        {
            cbo.Items.Add("Mã khách hàng");
            cbo.Items.Add("Tên khách hàng");
            cbo.SelectedIndex = 0;
        }

        private void dgvDanhSachKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string maKhachHang = dgvDanhSachKhachHang.CurrentRow.Cells[0].Value.ToString();
            khachhang kh = new khachhang();
            kh = XuLyDanhMucKhachHang.layThongTinKhachHangTuMaKhachHang(maKhachHang);
            txtMaKhachHang.Text = kh.ma_kh;
            txtTenKhachHang.Text = kh.ten_kh;
            txtSoDienThoai.Text = kh.so_dien_thoai;
            txtDiaChi.Text = kh.dia_chi;
            if (kh.gioi_tinh == "Nam")
                radNam.Checked = true;
            else
                radNu.Checked = true;

            dtpNgaySinh.Value = DateTime.Parse(kh.ngay_sinh.ToString());
        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
            khachhang kh = new khachhang();
            kh.ma_kh = txtMaKhachHang.Text.Trim();
            kh.ten_kh = txtTenKhachHang.Text.Trim();
            kh.ngay_sinh = DateTime.Parse(dtpNgaySinh.Value.ToShortDateString());
            kh.so_dien_thoai = txtSoDienThoai.Text.Trim();
            kh.dia_chi = txtDiaChi.Text.Trim();
            kh.gioi_tinh = (radNam.Checked) ? radNam.Text : radNu.Text;

            if (!XuLyDanhMucKhachHang.themKhachHang(kh))
            {
                MessageBox.Show("Thêm thất bại!");
            }
            else
            {
                MessageBox.Show("Thêm thành công!");
                hienThiDanhSachKhachHang(dgvDanhSachKhachHang);
            }
        }

        private void btnSuaKhachHang_Click(object sender, EventArgs e)
        {
            khachhang kh = new khachhang();
            kh.ma_kh = txtMaKhachHang.Text.Trim();
            kh.ten_kh = txtTenKhachHang.Text.Trim();
            kh.ngay_sinh = DateTime.Parse(dtpNgaySinh.Value.ToShortDateString());
            kh.so_dien_thoai = txtSoDienThoai.Text.Trim();
            kh.dia_chi = txtDiaChi.Text.Trim();
            kh.gioi_tinh = (radNam.Checked) ? radNam.Text : radNu.Text;

            if (!XuLyDanhMucKhachHang.capNhatThongTinKhachHang(kh))
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
            else
            {
                MessageBox.Show("Cập nhật thành công!");
                hienThiDanhSachKhachHang(dgvDanhSachKhachHang);
            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            txtMaKhachHang.Clear();
            txtTenKhachHang.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Value = DateTime.Now;

        }

        private void btnLoadDanhSach_Click(object sender, EventArgs e)
        {
            hienThiDanhSachKhachHang(dgvDanhSachKhachHang);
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

        private void btnTimKiemKhachHang_Click(object sender, EventArgs e)
        {
            string danhmuc = cboTimKiemKhachHang.Text.Trim();
            string tuKhoa = txtTimKiem.Text.Trim();

            dgvDanhSachKhachHang.DataSource = XuLyDanhMucKhachHang.timKiemKhachHang(danhmuc, tuKhoa);
        }
    }
}
