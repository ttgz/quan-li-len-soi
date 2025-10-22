
namespace GUI
{
    partial class frmQuanLyNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanLyNhanVien));
            this.btnResetForm = new System.Windows.Forms.Button();
            this.grpTTDG4 = new System.Windows.Forms.GroupBox();
            this.radNu = new System.Windows.Forms.RadioButton();
            this.radNam = new System.Windows.Forms.RadioButton();
            this.lblGTDG4 = new System.Windows.Forms.Label();
            this.cboChucVu = new System.Windows.Forms.ComboBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.txtTenTaiKhoan = new System.Windows.Forms.TextBox();
            this.txtTenNhanVien = new System.Windows.Forms.TextBox();
            this.txtMaNhanVien = new System.Windows.Forms.TextBox();
            this.lblLDG4 = new System.Windows.Forms.Label();
            this.lblSDTDG4 = new System.Windows.Forms.Label();
            this.lblDCDG4 = new System.Windows.Forms.Label();
            this.lblMKDG4 = new System.Windows.Forms.Label();
            this.lblTentkDG4 = new System.Windows.Forms.Label();
            this.lblNSDG4 = new System.Windows.Forms.Label();
            this.lblTDG4 = new System.Windows.Forms.Label();
            this.lblMDG4 = new System.Windows.Forms.Label();
            this.grpTKDG4 = new System.Windows.Forms.GroupBox();
            this.grpTIMDG4 = new System.Windows.Forms.GroupBox();
            this.cboTimKiemNhanVien = new System.Windows.Forms.ComboBox();
            this.btnTimKiemNhanVien = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnLoadDanhSach = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnThemNhanVien = new System.Windows.Forms.Button();
            this.btnXoaNhanVien = new System.Windows.Forms.Button();
            this.btnSuaNhanVien = new System.Windows.Forms.Button();
            this.grbDSDG = new System.Windows.Forms.GroupBox();
            this.dgvDanhSachNhanVien = new System.Windows.Forms.DataGridView();
            this.colMaDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaysinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenTKDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMatKhauDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiachi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTTDG4.SuspendLayout();
            this.grpTKDG4.SuspendLayout();
            this.grpTIMDG4.SuspendLayout();
            this.grbDSDG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // btnResetForm
            // 
            this.btnResetForm.BackColor = System.Drawing.Color.Transparent;
            this.btnResetForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetForm.Image = ((System.Drawing.Image)(resources.GetObject("btnResetForm.Image")));
            this.btnResetForm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnResetForm.Location = new System.Drawing.Point(182, 424);
            this.btnResetForm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(155, 63);
            this.btnResetForm.TabIndex = 54;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnResetForm.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnResetForm.UseVisualStyleBackColor = false;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // grpTTDG4
            // 
            this.grpTTDG4.Controls.Add(this.radNu);
            this.grpTTDG4.Controls.Add(this.radNam);
            this.grpTTDG4.Controls.Add(this.lblGTDG4);
            this.grpTTDG4.Controls.Add(this.cboChucVu);
            this.grpTTDG4.Controls.Add(this.txtDiaChi);
            this.grpTTDG4.Controls.Add(this.txtSoDienThoai);
            this.grpTTDG4.Controls.Add(this.dtpNgaySinh);
            this.grpTTDG4.Controls.Add(this.txtMatKhau);
            this.grpTTDG4.Controls.Add(this.txtTenTaiKhoan);
            this.grpTTDG4.Controls.Add(this.txtTenNhanVien);
            this.grpTTDG4.Controls.Add(this.txtMaNhanVien);
            this.grpTTDG4.Controls.Add(this.lblLDG4);
            this.grpTTDG4.Controls.Add(this.lblSDTDG4);
            this.grpTTDG4.Controls.Add(this.lblDCDG4);
            this.grpTTDG4.Controls.Add(this.lblMKDG4);
            this.grpTTDG4.Controls.Add(this.lblTentkDG4);
            this.grpTTDG4.Controls.Add(this.lblNSDG4);
            this.grpTTDG4.Controls.Add(this.lblTDG4);
            this.grpTTDG4.Controls.Add(this.lblMDG4);
            this.grpTTDG4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTTDG4.Location = new System.Drawing.Point(22, 178);
            this.grpTTDG4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTTDG4.Name = "grpTTDG4";
            this.grpTTDG4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTTDG4.Size = new System.Drawing.Size(1131, 248);
            this.grpTTDG4.TabIndex = 49;
            this.grpTTDG4.TabStop = false;
            this.grpTTDG4.Text = "Thông Tin Nhân Viên";
            // 
            // radNu
            // 
            this.radNu.AutoSize = true;
            this.radNu.Location = new System.Drawing.Point(815, 24);
            this.radNu.Name = "radNu";
            this.radNu.Size = new System.Drawing.Size(51, 24);
            this.radNu.TabIndex = 22;
            this.radNu.TabStop = true;
            this.radNu.Text = "Nữ";
            this.radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            this.radNam.AutoSize = true;
            this.radNam.Location = new System.Drawing.Point(730, 24);
            this.radNam.Name = "radNam";
            this.radNam.Size = new System.Drawing.Size(65, 24);
            this.radNam.TabIndex = 21;
            this.radNam.TabStop = true;
            this.radNam.Text = "Nam";
            this.radNam.UseVisualStyleBackColor = true;
            // 
            // lblGTDG4
            // 
            this.lblGTDG4.AutoSize = true;
            this.lblGTDG4.Location = new System.Drawing.Point(598, 23);
            this.lblGTDG4.Name = "lblGTDG4";
            this.lblGTDG4.Size = new System.Drawing.Size(81, 20);
            this.lblGTDG4.TabIndex = 20;
            this.lblGTDG4.Text = "Giới Tính:";
            // 
            // cboChucVu
            // 
            this.cboChucVu.FormattingEnabled = true;
            this.cboChucVu.Location = new System.Drawing.Point(730, 163);
            this.cboChucVu.Name = "cboChucVu";
            this.cboChucVu.Size = new System.Drawing.Size(281, 28);
            this.cboChucVu.TabIndex = 18;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.AllowDrop = true;
            this.txtDiaChi.AutoCompleteCustomSource.AddRange(new string[] {
            "Nam",
            "Nữ"});
            this.txtDiaChi.Location = new System.Drawing.Point(730, 67);
            this.txtDiaChi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(281, 26);
            this.txtDiaChi.TabIndex = 16;
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Location = new System.Drawing.Point(730, 119);
            this.txtSoDienThoai.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(281, 26);
            this.txtSoDienThoai.TabIndex = 17;
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(248, 123);
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(281, 26);
            this.dtpNgaySinh.TabIndex = 12;
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(248, 212);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(281, 26);
            this.txtMatKhau.TabIndex = 14;
            // 
            // txtTenTaiKhoan
            // 
            this.txtTenTaiKhoan.Location = new System.Drawing.Point(248, 169);
            this.txtTenTaiKhoan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenTaiKhoan.Name = "txtTenTaiKhoan";
            this.txtTenTaiKhoan.Size = new System.Drawing.Size(281, 26);
            this.txtTenTaiKhoan.TabIndex = 13;
            // 
            // txtTenNhanVien
            // 
            this.txtTenNhanVien.Location = new System.Drawing.Point(248, 70);
            this.txtTenNhanVien.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenNhanVien.Name = "txtTenNhanVien";
            this.txtTenNhanVien.Size = new System.Drawing.Size(281, 26);
            this.txtTenNhanVien.TabIndex = 11;
            // 
            // txtMaNhanVien
            // 
            this.txtMaNhanVien.Location = new System.Drawing.Point(248, 23);
            this.txtMaNhanVien.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMaNhanVien.Name = "txtMaNhanVien";
            this.txtMaNhanVien.Size = new System.Drawing.Size(281, 26);
            this.txtMaNhanVien.TabIndex = 10;
            // 
            // lblLDG4
            // 
            this.lblLDG4.AutoSize = true;
            this.lblLDG4.Location = new System.Drawing.Point(598, 171);
            this.lblLDG4.Name = "lblLDG4";
            this.lblLDG4.Size = new System.Drawing.Size(70, 20);
            this.lblLDG4.TabIndex = 8;
            this.lblLDG4.Text = "Chức vụ";
            // 
            // lblSDTDG4
            // 
            this.lblSDTDG4.AutoSize = true;
            this.lblSDTDG4.Location = new System.Drawing.Point(598, 122);
            this.lblSDTDG4.Name = "lblSDTDG4";
            this.lblSDTDG4.Size = new System.Drawing.Size(119, 20);
            this.lblSDTDG4.TabIndex = 7;
            this.lblSDTDG4.Text = "Số Điện Thoại:";
            // 
            // lblDCDG4
            // 
            this.lblDCDG4.AutoSize = true;
            this.lblDCDG4.Location = new System.Drawing.Point(598, 73);
            this.lblDCDG4.Name = "lblDCDG4";
            this.lblDCDG4.Size = new System.Drawing.Size(69, 20);
            this.lblDCDG4.TabIndex = 6;
            this.lblDCDG4.Text = "Địa Chỉ:";
            // 
            // lblMKDG4
            // 
            this.lblMKDG4.AutoSize = true;
            this.lblMKDG4.Location = new System.Drawing.Point(118, 221);
            this.lblMKDG4.Name = "lblMKDG4";
            this.lblMKDG4.Size = new System.Drawing.Size(85, 20);
            this.lblMKDG4.TabIndex = 4;
            this.lblMKDG4.Text = "Mật Khẩu:";
            // 
            // lblTentkDG4
            // 
            this.lblTentkDG4.AutoSize = true;
            this.lblTentkDG4.Location = new System.Drawing.Point(118, 172);
            this.lblTentkDG4.Name = "lblTentkDG4";
            this.lblTentkDG4.Size = new System.Drawing.Size(68, 20);
            this.lblTentkDG4.TabIndex = 3;
            this.lblTentkDG4.Text = "Tên TK:";
            // 
            // lblNSDG4
            // 
            this.lblNSDG4.AutoSize = true;
            this.lblNSDG4.Location = new System.Drawing.Point(118, 123);
            this.lblNSDG4.Name = "lblNSDG4";
            this.lblNSDG4.Size = new System.Drawing.Size(90, 20);
            this.lblNSDG4.TabIndex = 2;
            this.lblNSDG4.Text = "Ngày Sinh:";
            // 
            // lblTDG4
            // 
            this.lblTDG4.AutoSize = true;
            this.lblTDG4.Location = new System.Drawing.Point(118, 74);
            this.lblTDG4.Name = "lblTDG4";
            this.lblTDG4.Size = new System.Drawing.Size(119, 20);
            this.lblTDG4.TabIndex = 1;
            this.lblTDG4.Text = "Tên Nhân Viên";
            // 
            // lblMDG4
            // 
            this.lblMDG4.AutoSize = true;
            this.lblMDG4.Location = new System.Drawing.Point(118, 25);
            this.lblMDG4.Name = "lblMDG4";
            this.lblMDG4.Size = new System.Drawing.Size(114, 20);
            this.lblMDG4.TabIndex = 0;
            this.lblMDG4.Text = "Mã Nhân Viên";
            // 
            // grpTKDG4
            // 
            this.grpTKDG4.Controls.Add(this.grpTIMDG4);
            this.grpTKDG4.Controls.Add(this.btnLoadDanhSach);
            this.grpTKDG4.Controls.Add(this.btnHome);
            this.grpTKDG4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTKDG4.Location = new System.Drawing.Point(22, 63);
            this.grpTKDG4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTKDG4.Name = "grpTKDG4";
            this.grpTKDG4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTKDG4.Size = new System.Drawing.Size(1219, 89);
            this.grpTKDG4.TabIndex = 47;
            this.grpTKDG4.TabStop = false;
            this.grpTKDG4.Text = "Tìm Kiếm Nhân Viên";
            // 
            // grpTIMDG4
            // 
            this.grpTIMDG4.Controls.Add(this.cboTimKiemNhanVien);
            this.grpTIMDG4.Controls.Add(this.btnTimKiemNhanVien);
            this.grpTIMDG4.Controls.Add(this.txtTimKiem);
            this.grpTIMDG4.Location = new System.Drawing.Point(95, 35);
            this.grpTIMDG4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTIMDG4.Name = "grpTIMDG4";
            this.grpTIMDG4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTIMDG4.Size = new System.Drawing.Size(664, 54);
            this.grpTIMDG4.TabIndex = 0;
            this.grpTIMDG4.TabStop = false;
            this.grpTIMDG4.Text = "Tìm Theo";
            // 
            // cboTimKiemNhanVien
            // 
            this.cboTimKiemNhanVien.FormattingEnabled = true;
            this.cboTimKiemNhanVien.Location = new System.Drawing.Point(35, 22);
            this.cboTimKiemNhanVien.Name = "cboTimKiemNhanVien";
            this.cboTimKiemNhanVien.Size = new System.Drawing.Size(155, 28);
            this.cboTimKiemNhanVien.TabIndex = 15;
            // 
            // btnTimKiemNhanVien
            // 
            this.btnTimKiemNhanVien.Location = new System.Drawing.Point(422, 22);
            this.btnTimKiemNhanVien.Name = "btnTimKiemNhanVien";
            this.btnTimKiemNhanVien.Size = new System.Drawing.Size(97, 32);
            this.btnTimKiemNhanVien.TabIndex = 14;
            this.btnTimKiemNhanVien.Text = "Tìm";
            this.btnTimKiemNhanVien.UseVisualStyleBackColor = true;
            this.btnTimKiemNhanVien.Click += new System.EventHandler(this.btnTimKiemNhanVien_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(196, 24);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(220, 26);
            this.txtTimKiem.TabIndex = 11;
            // 
            // btnLoadDanhSach
            // 
            this.btnLoadDanhSach.BackColor = System.Drawing.Color.White;
            this.btnLoadDanhSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadDanhSach.Image = ((System.Drawing.Image)(resources.GetObject("btnLoadDanhSach.Image")));
            this.btnLoadDanhSach.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLoadDanhSach.Location = new System.Drawing.Point(815, 20);
            this.btnLoadDanhSach.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLoadDanhSach.Name = "btnLoadDanhSach";
            this.btnLoadDanhSach.Size = new System.Drawing.Size(242, 61);
            this.btnLoadDanhSach.TabIndex = 48;
            this.btnLoadDanhSach.Text = "Load Danh Sách";
            this.btnLoadDanhSach.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLoadDanhSach.UseVisualStyleBackColor = false;
            this.btnLoadDanhSach.Click += new System.EventHandler(this.btnLoadDanhSach_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.Image = ((System.Drawing.Image)(resources.GetObject("btnHome.Image")));
            this.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Location = new System.Drawing.Point(1088, 18);
            this.btnHome.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(137, 59);
            this.btnHome.TabIndex = 37;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnThemNhanVien
            // 
            this.btnThemNhanVien.BackColor = System.Drawing.Color.Transparent;
            this.btnThemNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanVien.Image = ((System.Drawing.Image)(resources.GetObject("btnThemNhanVien.Image")));
            this.btnThemNhanVien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemNhanVien.Location = new System.Drawing.Point(359, 424);
            this.btnThemNhanVien.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemNhanVien.Name = "btnThemNhanVien";
            this.btnThemNhanVien.Size = new System.Drawing.Size(153, 62);
            this.btnThemNhanVien.TabIndex = 50;
            this.btnThemNhanVien.Text = "Thêm";
            this.btnThemNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnThemNhanVien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThemNhanVien.UseVisualStyleBackColor = false;
            this.btnThemNhanVien.Click += new System.EventHandler(this.btnThemNhanVien_Click);
            // 
            // btnXoaNhanVien
            // 
            this.btnXoaNhanVien.BackColor = System.Drawing.Color.Transparent;
            this.btnXoaNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaNhanVien.Image = ((System.Drawing.Image)(resources.GetObject("btnXoaNhanVien.Image")));
            this.btnXoaNhanVien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoaNhanVien.Location = new System.Drawing.Point(752, 424);
            this.btnXoaNhanVien.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnXoaNhanVien.Name = "btnXoaNhanVien";
            this.btnXoaNhanVien.Size = new System.Drawing.Size(136, 62);
            this.btnXoaNhanVien.TabIndex = 52;
            this.btnXoaNhanVien.Text = "Xóa";
            this.btnXoaNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnXoaNhanVien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnXoaNhanVien.UseVisualStyleBackColor = false;
            this.btnXoaNhanVien.Click += new System.EventHandler(this.btnXoaNhanVien_Click);
            // 
            // btnSuaNhanVien
            // 
            this.btnSuaNhanVien.BackColor = System.Drawing.Color.Transparent;
            this.btnSuaNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaNhanVien.Image = ((System.Drawing.Image)(resources.GetObject("btnSuaNhanVien.Image")));
            this.btnSuaNhanVien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuaNhanVien.Location = new System.Drawing.Point(558, 425);
            this.btnSuaNhanVien.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSuaNhanVien.Name = "btnSuaNhanVien";
            this.btnSuaNhanVien.Size = new System.Drawing.Size(143, 62);
            this.btnSuaNhanVien.TabIndex = 51;
            this.btnSuaNhanVien.Text = "Sửa";
            this.btnSuaNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSuaNhanVien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSuaNhanVien.UseVisualStyleBackColor = false;
            this.btnSuaNhanVien.Click += new System.EventHandler(this.btnSuaNhanVien_Click);
            // 
            // grbDSDG
            // 
            this.grbDSDG.Controls.Add(this.dgvDanhSachNhanVien);
            this.grbDSDG.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbDSDG.Location = new System.Drawing.Point(24, 484);
            this.grbDSDG.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grbDSDG.Name = "grbDSDG";
            this.grbDSDG.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grbDSDG.Size = new System.Drawing.Size(1130, 218);
            this.grbDSDG.TabIndex = 53;
            this.grbDSDG.TabStop = false;
            this.grbDSDG.Text = "Danh Sách Nhân Viên";
            // 
            // dgvDanhSachNhanVien
            // 
            this.dgvDanhSachNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDG,
            this.colTenDG,
            this.colGioitinh,
            this.colNgaysinh,
            this.colSDT,
            this.colTenTKDG,
            this.colMatKhauDG,
            this.colDiachi,
            this.colLoaiDG});
            this.dgvDanhSachNhanVien.Location = new System.Drawing.Point(15, 20);
            this.dgvDanhSachNhanVien.MultiSelect = false;
            this.dgvDanhSachNhanVien.Name = "dgvDanhSachNhanVien";
            this.dgvDanhSachNhanVien.RowHeadersVisible = false;
            this.dgvDanhSachNhanVien.RowHeadersWidth = 51;
            this.dgvDanhSachNhanVien.RowTemplate.Height = 24;
            this.dgvDanhSachNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachNhanVien.Size = new System.Drawing.Size(1260, 192);
            this.dgvDanhSachNhanVien.TabIndex = 0;
            this.dgvDanhSachNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSachNhanVien_CellClick);
            // 
            // colMaDG
            // 
            this.colMaDG.DataPropertyName = "ma_nv";
            this.colMaDG.HeaderText = "Mã Nhân Viên";
            this.colMaDG.MinimumWidth = 6;
            this.colMaDG.Name = "colMaDG";
            this.colMaDG.Width = 125;
            // 
            // colTenDG
            // 
            this.colTenDG.DataPropertyName = "ten_nv";
            this.colTenDG.HeaderText = "Tên Nhân Viên";
            this.colTenDG.MinimumWidth = 6;
            this.colTenDG.Name = "colTenDG";
            this.colTenDG.Width = 125;
            // 
            // colGioitinh
            // 
            this.colGioitinh.DataPropertyName = "gioi_tinh";
            this.colGioitinh.HeaderText = "Giới Tính";
            this.colGioitinh.MinimumWidth = 6;
            this.colGioitinh.Name = "colGioitinh";
            this.colGioitinh.Width = 125;
            // 
            // colNgaysinh
            // 
            this.colNgaysinh.DataPropertyName = "ngay_sinh";
            this.colNgaysinh.HeaderText = "Ngày Sinh";
            this.colNgaysinh.MinimumWidth = 6;
            this.colNgaysinh.Name = "colNgaysinh";
            this.colNgaysinh.Width = 125;
            // 
            // colSDT
            // 
            this.colSDT.DataPropertyName = "so_dien_thoai";
            this.colSDT.HeaderText = "Số Điện Thoại";
            this.colSDT.MinimumWidth = 6;
            this.colSDT.Name = "colSDT";
            this.colSDT.Width = 125;
            // 
            // colTenTKDG
            // 
            this.colTenTKDG.DataPropertyName = "ten_tk";
            this.colTenTKDG.HeaderText = "Tên tài khoản";
            this.colTenTKDG.MinimumWidth = 6;
            this.colTenTKDG.Name = "colTenTKDG";
            this.colTenTKDG.Width = 125;
            // 
            // colMatKhauDG
            // 
            this.colMatKhauDG.DataPropertyName = "mat_khau";
            this.colMatKhauDG.HeaderText = "Mật Khẩu ";
            this.colMatKhauDG.MinimumWidth = 6;
            this.colMatKhauDG.Name = "colMatKhauDG";
            this.colMatKhauDG.Width = 125;
            // 
            // colDiachi
            // 
            this.colDiachi.DataPropertyName = "dia_chi";
            this.colDiachi.HeaderText = "Địa Chỉ";
            this.colDiachi.MinimumWidth = 6;
            this.colDiachi.Name = "colDiachi";
            this.colDiachi.Width = 125;
            // 
            // colLoaiDG
            // 
            this.colLoaiDG.DataPropertyName = "chuc_vu";
            this.colLoaiDG.HeaderText = "Chức vụ";
            this.colLoaiDG.MinimumWidth = 6;
            this.colLoaiDG.Name = "colLoaiDG";
            this.colLoaiDG.Width = 125;
            // 
            // frmQuanLyNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1341, 774);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.grpTTDG4);
            this.Controls.Add(this.grpTKDG4);
            this.Controls.Add(this.btnThemNhanVien);
            this.Controls.Add(this.btnXoaNhanVien);
            this.Controls.Add(this.btnSuaNhanVien);
            this.Controls.Add(this.grbDSDG);
            this.Name = "frmQuanLyNhanVien";
            this.Text = "Quản Lý Nhân Viên";
            this.Load += new System.EventHandler(this.FormQuanLyNhanVien_Load);
            this.grpTTDG4.ResumeLayout(false);
            this.grpTTDG4.PerformLayout();
            this.grpTKDG4.ResumeLayout(false);
            this.grpTIMDG4.ResumeLayout(false);
            this.grpTIMDG4.PerformLayout();
            this.grbDSDG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachNhanVien)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.GroupBox grpTTDG4;
        private System.Windows.Forms.ComboBox cboChucVu;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtTenTaiKhoan;
        private System.Windows.Forms.TextBox txtTenNhanVien;
        private System.Windows.Forms.TextBox txtMaNhanVien;
        private System.Windows.Forms.Label lblLDG4;
        private System.Windows.Forms.Label lblSDTDG4;
        private System.Windows.Forms.Label lblDCDG4;
        private System.Windows.Forms.Label lblMKDG4;
        private System.Windows.Forms.Label lblTentkDG4;
        private System.Windows.Forms.Label lblNSDG4;
        private System.Windows.Forms.Label lblTDG4;
        private System.Windows.Forms.Label lblMDG4;
        private System.Windows.Forms.GroupBox grpTKDG4;
        private System.Windows.Forms.GroupBox grpTIMDG4;
        private System.Windows.Forms.ComboBox cboTimKiemNhanVien;
        private System.Windows.Forms.Button btnTimKiemNhanVien;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnThemNhanVien;
        private System.Windows.Forms.Button btnXoaNhanVien;
        private System.Windows.Forms.Button btnSuaNhanVien;
        private System.Windows.Forms.Button btnLoadDanhSach;
        private System.Windows.Forms.GroupBox grbDSDG;
        private System.Windows.Forms.DataGridView dgvDanhSachNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaysinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenTKDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMatKhauDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiachi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiDG;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.Label lblGTDG4;
    }
}