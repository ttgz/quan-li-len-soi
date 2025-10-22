
namespace GUI
{
    partial class frmTrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.mnuDanhSach = new System.Windows.Forms.MenuStrip();
            this.mniTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mniDangyTT = new System.Windows.Forms.ToolStripMenuItem();
            this.mniDoiMatKhauDG = new System.Windows.Forms.ToolStripMenuItem();
            this.mniDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mniQuanLyLenSoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mniQuanLyDonHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mniQuanLyKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mniQuanLyNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.lblThongTinDangNhap = new System.Windows.Forms.Label();
            this.mnuDanhSach.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.Location = new System.Drawing.Point(12, 172);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(148, 42);
            this.btnDangNhap.TabIndex = 17;
            this.btnDangNhap.Text = "Đăng Nhập";
            this.btnDangNhap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDangNhap.UseVisualStyleBackColor = true;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.SteelBlue;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Yellow;
            this.lblTieuDe.Location = new System.Drawing.Point(173, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1537, 24);
            this.lblTieuDe.TabIndex = 12;
            this.lblTieuDe.Text = "Quản Lý Bán Hàng Len Sợi";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mnuDanhSach
            // 
            this.mnuDanhSach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.mnuDanhSach.Dock = System.Windows.Forms.DockStyle.Left;
            this.mnuDanhSach.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuDanhSach.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnuDanhSach.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mniTaiKhoan,
            this.mniDanhMuc});
            this.mnuDanhSach.Location = new System.Drawing.Point(0, 0);
            this.mnuDanhSach.Name = "mnuDanhSach";
            this.mnuDanhSach.Padding = new System.Windows.Forms.Padding(10, 2, 0, 2);
            this.mnuDanhSach.Size = new System.Drawing.Size(173, 900);
            this.mnuDanhSach.TabIndex = 13;
            // 
            // mniTaiKhoan
            // 
            this.mniTaiKhoan.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.mniTaiKhoan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mniDangyTT,
            this.mniDoiMatKhauDG});
            this.mniTaiKhoan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mniTaiKhoan.Name = "mniTaiKhoan";
            this.mniTaiKhoan.Size = new System.Drawing.Size(152, 36);
            this.mniTaiKhoan.Text = "Tài Khoản";
            // 
            // mniDangyTT
            // 
            this.mniDangyTT.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.mniDangyTT.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mniDangyTT.Name = "mniDangyTT";
            this.mniDangyTT.Size = new System.Drawing.Size(278, 36);
            this.mniDangyTT.Text = "Đăng Ký";
            // 
            // mniDoiMatKhauDG
            // 
            this.mniDoiMatKhauDG.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.mniDoiMatKhauDG.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mniDoiMatKhauDG.Name = "mniDoiMatKhauDG";
            this.mniDoiMatKhauDG.Size = new System.Drawing.Size(278, 36);
            this.mniDoiMatKhauDG.Text = "Đổi Mật Khẩu";
            // 
            // mniDanhMuc
            // 
            this.mniDanhMuc.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.mniDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mniQuanLyLenSoi,
            this.mniQuanLyDonHang,
            this.mniQuanLyKhachHang,
            this.mniQuanLyNhanVien});
            this.mniDanhMuc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mniDanhMuc.Name = "mniDanhMuc";
            this.mniDanhMuc.Size = new System.Drawing.Size(152, 36);
            this.mniDanhMuc.Text = " Danh Mục";
            this.mniDanhMuc.Click += new System.EventHandler(this.mniDanhMuc_Click);
            // 
            // mniQuanLyLenSoi
            // 
            this.mniQuanLyLenSoi.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.mniQuanLyLenSoi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mniQuanLyLenSoi.Name = "mniQuanLyLenSoi";
            this.mniQuanLyLenSoi.Size = new System.Drawing.Size(373, 36);
            this.mniQuanLyLenSoi.Text = "Quản Lý Len Sợi";
            this.mniQuanLyLenSoi.Click += new System.EventHandler(this.mniQuanLyLenSoi_Click);
            // 
            // mniQuanLyDonHang
            // 
            this.mniQuanLyDonHang.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.mniQuanLyDonHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mniQuanLyDonHang.Name = "mniQuanLyDonHang";
            this.mniQuanLyDonHang.Size = new System.Drawing.Size(373, 36);
            this.mniQuanLyDonHang.Text = "Quản Lý Đơn Hàng";
            this.mniQuanLyDonHang.Click += new System.EventHandler(this.mniQuanLyDonHang_Click);
            // 
            // mniQuanLyKhachHang
            // 
            this.mniQuanLyKhachHang.Name = "mniQuanLyKhachHang";
            this.mniQuanLyKhachHang.Size = new System.Drawing.Size(373, 36);
            this.mniQuanLyKhachHang.Text = "Quản Lý Khách Hàng";
            this.mniQuanLyKhachHang.Click += new System.EventHandler(this.mniQuanLyKhachHang_Click);
            // 
            // mniQuanLyNhanVien
            // 
            this.mniQuanLyNhanVien.Name = "mniQuanLyNhanVien";
            this.mniQuanLyNhanVien.Size = new System.Drawing.Size(373, 36);
            this.mniQuanLyNhanVien.Text = "Quản lý Nhân Viên";
            this.mniQuanLyNhanVien.Click += new System.EventHandler(this.mniQuanLyNhanVien_Click);
            // 
            // lblThongTinDangNhap
            // 
            this.lblThongTinDangNhap.AutoSize = true;
            this.lblThongTinDangNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinDangNhap.Location = new System.Drawing.Point(12, 125);
            this.lblThongTinDangNhap.Name = "lblThongTinDangNhap";
            this.lblThongTinDangNhap.Size = new System.Drawing.Size(0, 20);
            this.lblThongTinDangNhap.TabIndex = 19;
            // 
            // frmTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1710, 900);
            this.Controls.Add(this.lblThongTinDangNhap);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.mnuDanhSach);
            this.IsMdiContainer = true;
            this.Name = "frmTrangChu";
            this.Text = "Trang Chủ";
            this.Load += new System.EventHandler(this.FrmTrangChu_Load);
            this.mnuDanhSach.ResumeLayout(false);
            this.mnuDanhSach.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.MenuStrip mnuDanhSach;
        private System.Windows.Forms.ToolStripMenuItem mniTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem mniDangyTT;
        private System.Windows.Forms.ToolStripMenuItem mniDoiMatKhauDG;
        private System.Windows.Forms.ToolStripMenuItem mniDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mniQuanLyLenSoi;
        private System.Windows.Forms.ToolStripMenuItem mniQuanLyDonHang;
        private System.Windows.Forms.ToolStripMenuItem mniQuanLyKhachHang;
        private System.Windows.Forms.Label lblThongTinDangNhap;
        private System.Windows.Forms.ToolStripMenuItem mniQuanLyNhanVien;
    }
}