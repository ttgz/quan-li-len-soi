
namespace GUI
{
    partial class frmQuanLyKhachHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanLyKhachHang));
            this.btnResetForm = new System.Windows.Forms.Button();
            this.grp = new System.Windows.Forms.GroupBox();
            this.radNu = new System.Windows.Forms.RadioButton();
            this.radNam = new System.Windows.Forms.RadioButton();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txtTenKhachHang = new System.Windows.Forms.TextBox();
            this.txtMaKhachHang = new System.Windows.Forms.TextBox();
            this.lblSDTDG4 = new System.Windows.Forms.Label();
            this.lblDCDG4 = new System.Windows.Forms.Label();
            this.lblGTDG4 = new System.Windows.Forms.Label();
            this.lblNSDG4 = new System.Windows.Forms.Label();
            this.lblTDG4 = new System.Windows.Forms.Label();
            this.lblMDG4 = new System.Windows.Forms.Label();
            this.grpTKDG4 = new System.Windows.Forms.GroupBox();
            this.grpTIMDG4 = new System.Windows.Forms.GroupBox();
            this.cboTimKiemKhachHang = new System.Windows.Forms.ComboBox();
            this.btnTimKiemKhachHang = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnLoadDanhSach = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnThemKhachHang = new System.Windows.Forms.Button();
            this.btnSuaKhachHang = new System.Windows.Forms.Button();
            this.grbDSDG = new System.Windows.Forms.GroupBox();
            this.dgvDanhSachKhachHang = new System.Windows.Forms.DataGridView();
            this.colMaDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaysinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiachi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grp.SuspendLayout();
            this.grpTKDG4.SuspendLayout();
            this.grpTIMDG4.SuspendLayout();
            this.grbDSDG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachKhachHang)).BeginInit();
            this.SuspendLayout();
            // 
            // btnResetForm
            // 
            this.btnResetForm.BackColor = System.Drawing.Color.Transparent;
            this.btnResetForm.Image = ((System.Drawing.Image)(resources.GetObject("btnResetForm.Image")));
            this.btnResetForm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnResetForm.Location = new System.Drawing.Point(264, 409);
            this.btnResetForm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(116, 63);
            this.btnResetForm.TabIndex = 54;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnResetForm.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnResetForm.UseVisualStyleBackColor = false;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // grp
            // 
            this.grp.Controls.Add(this.radNu);
            this.grp.Controls.Add(this.radNam);
            this.grp.Controls.Add(this.txtDiaChi);
            this.grp.Controls.Add(this.txtSoDienThoai);
            this.grp.Controls.Add(this.dtpNgaySinh);
            this.grp.Controls.Add(this.txtTenKhachHang);
            this.grp.Controls.Add(this.txtMaKhachHang);
            this.grp.Controls.Add(this.lblSDTDG4);
            this.grp.Controls.Add(this.lblDCDG4);
            this.grp.Controls.Add(this.lblGTDG4);
            this.grp.Controls.Add(this.lblNSDG4);
            this.grp.Controls.Add(this.lblTDG4);
            this.grp.Controls.Add(this.lblMDG4);
            this.grp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp.Location = new System.Drawing.Point(12, 163);
            this.grp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp.Name = "grp";
            this.grp.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grp.Size = new System.Drawing.Size(1131, 248);
            this.grp.TabIndex = 49;
            this.grp.TabStop = false;
            this.grp.Text = "Thông Tin Khách Hàng";
            // 
            // radNu
            // 
            this.radNu.AutoSize = true;
            this.radNu.Location = new System.Drawing.Point(825, 20);
            this.radNu.Name = "radNu";
            this.radNu.Size = new System.Drawing.Size(51, 24);
            this.radNu.TabIndex = 19;
            this.radNu.TabStop = true;
            this.radNu.Text = "Nữ";
            this.radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            this.radNam.AutoSize = true;
            this.radNam.Location = new System.Drawing.Point(745, 21);
            this.radNam.Name = "radNam";
            this.radNam.Size = new System.Drawing.Size(65, 24);
            this.radNam.TabIndex = 18;
            this.radNam.TabStop = true;
            this.radNam.Text = "Nam";
            this.radNam.UseVisualStyleBackColor = true;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.AllowDrop = true;
            this.txtDiaChi.AutoCompleteCustomSource.AddRange(new string[] {
            "Nam",
            "Nữ"});
            this.txtDiaChi.Location = new System.Drawing.Point(745, 70);
            this.txtDiaChi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(281, 26);
            this.txtDiaChi.TabIndex = 16;
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Location = new System.Drawing.Point(745, 116);
            this.txtSoDienThoai.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(281, 26);
            this.txtSoDienThoai.TabIndex = 17;
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(252, 122);
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(281, 26);
            this.dtpNgaySinh.TabIndex = 12;
            // 
            // txtTenKhachHang
            // 
            this.txtTenKhachHang.Location = new System.Drawing.Point(252, 67);
            this.txtTenKhachHang.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenKhachHang.Name = "txtTenKhachHang";
            this.txtTenKhachHang.Size = new System.Drawing.Size(281, 26);
            this.txtTenKhachHang.TabIndex = 11;
            // 
            // txtMaKhachHang
            // 
            this.txtMaKhachHang.Location = new System.Drawing.Point(252, 18);
            this.txtMaKhachHang.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMaKhachHang.Name = "txtMaKhachHang";
            this.txtMaKhachHang.Size = new System.Drawing.Size(281, 26);
            this.txtMaKhachHang.TabIndex = 10;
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
            // lblGTDG4
            // 
            this.lblGTDG4.AutoSize = true;
            this.lblGTDG4.Location = new System.Drawing.Point(598, 24);
            this.lblGTDG4.Name = "lblGTDG4";
            this.lblGTDG4.Size = new System.Drawing.Size(81, 20);
            this.lblGTDG4.TabIndex = 5;
            this.lblGTDG4.Text = "Giới Tính:";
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
            this.lblTDG4.Location = new System.Drawing.Point(89, 73);
            this.lblTDG4.Name = "lblTDG4";
            this.lblTDG4.Size = new System.Drawing.Size(134, 20);
            this.lblTDG4.TabIndex = 1;
            this.lblTDG4.Text = "Tên Khách Hàng";
            // 
            // lblMDG4
            // 
            this.lblMDG4.AutoSize = true;
            this.lblMDG4.Location = new System.Drawing.Point(95, 25);
            this.lblMDG4.Name = "lblMDG4";
            this.lblMDG4.Size = new System.Drawing.Size(129, 20);
            this.lblMDG4.TabIndex = 0;
            this.lblMDG4.Text = "Mã Khách Hàng";
            // 
            // grpTKDG4
            // 
            this.grpTKDG4.Controls.Add(this.grpTIMDG4);
            this.grpTKDG4.Controls.Add(this.btnLoadDanhSach);
            this.grpTKDG4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTKDG4.Location = new System.Drawing.Point(12, 48);
            this.grpTKDG4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTKDG4.Name = "grpTKDG4";
            this.grpTKDG4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTKDG4.Size = new System.Drawing.Size(1081, 89);
            this.grpTKDG4.TabIndex = 47;
            this.grpTKDG4.TabStop = false;
            this.grpTKDG4.Text = "Tìm Kiếm Khách Hàng";
            // 
            // grpTIMDG4
            // 
            this.grpTIMDG4.Controls.Add(this.cboTimKiemKhachHang);
            this.grpTIMDG4.Controls.Add(this.btnTimKiemKhachHang);
            this.grpTIMDG4.Controls.Add(this.txtTimKiem);
            this.grpTIMDG4.Location = new System.Drawing.Point(86, 18);
            this.grpTIMDG4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTIMDG4.Name = "grpTIMDG4";
            this.grpTIMDG4.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpTIMDG4.Size = new System.Drawing.Size(647, 71);
            this.grpTIMDG4.TabIndex = 0;
            this.grpTIMDG4.TabStop = false;
            this.grpTIMDG4.Text = "Tìm Theo";
            // 
            // cboTimKiemKhachHang
            // 
            this.cboTimKiemKhachHang.FormattingEnabled = true;
            this.cboTimKiemKhachHang.Location = new System.Drawing.Point(35, 22);
            this.cboTimKiemKhachHang.Name = "cboTimKiemKhachHang";
            this.cboTimKiemKhachHang.Size = new System.Drawing.Size(155, 28);
            this.cboTimKiemKhachHang.TabIndex = 15;
            // 
            // btnTimKiemKhachHang
            // 
            this.btnTimKiemKhachHang.Location = new System.Drawing.Point(442, 15);
            this.btnTimKiemKhachHang.Name = "btnTimKiemKhachHang";
            this.btnTimKiemKhachHang.Size = new System.Drawing.Size(101, 46);
            this.btnTimKiemKhachHang.TabIndex = 14;
            this.btnTimKiemKhachHang.Text = "Tìm";
            this.btnTimKiemKhachHang.UseVisualStyleBackColor = true;
            this.btnTimKiemKhachHang.Click += new System.EventHandler(this.btnTimKiemKhachHang_Click);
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
            this.btnLoadDanhSach.Location = new System.Drawing.Point(759, 18);
            this.btnLoadDanhSach.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLoadDanhSach.Name = "btnLoadDanhSach";
            this.btnLoadDanhSach.Size = new System.Drawing.Size(227, 61);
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
            this.btnHome.Location = new System.Drawing.Point(1099, 61);
            this.btnHome.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(139, 59);
            this.btnHome.TabIndex = 37;
            this.btnHome.Text = "Home";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnThemKhachHang
            // 
            this.btnThemKhachHang.BackColor = System.Drawing.Color.Transparent;
            this.btnThemKhachHang.Image = ((System.Drawing.Image)(resources.GetObject("btnThemKhachHang.Image")));
            this.btnThemKhachHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemKhachHang.Location = new System.Drawing.Point(438, 410);
            this.btnThemKhachHang.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemKhachHang.Name = "btnThemKhachHang";
            this.btnThemKhachHang.Size = new System.Drawing.Size(120, 62);
            this.btnThemKhachHang.TabIndex = 50;
            this.btnThemKhachHang.Text = "Thêm";
            this.btnThemKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnThemKhachHang.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThemKhachHang.UseVisualStyleBackColor = false;
            this.btnThemKhachHang.Click += new System.EventHandler(this.btnThemKhachHang_Click);
            // 
            // btnSuaKhachHang
            // 
            this.btnSuaKhachHang.BackColor = System.Drawing.Color.Transparent;
            this.btnSuaKhachHang.Image = ((System.Drawing.Image)(resources.GetObject("btnSuaKhachHang.Image")));
            this.btnSuaKhachHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuaKhachHang.Location = new System.Drawing.Point(626, 410);
            this.btnSuaKhachHang.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSuaKhachHang.Name = "btnSuaKhachHang";
            this.btnSuaKhachHang.Size = new System.Drawing.Size(119, 62);
            this.btnSuaKhachHang.TabIndex = 51;
            this.btnSuaKhachHang.Text = "Sửa";
            this.btnSuaKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSuaKhachHang.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSuaKhachHang.UseVisualStyleBackColor = false;
            this.btnSuaKhachHang.Click += new System.EventHandler(this.btnSuaKhachHang_Click);
            // 
            // grbDSDG
            // 
            this.grbDSDG.Controls.Add(this.dgvDanhSachKhachHang);
            this.grbDSDG.Location = new System.Drawing.Point(14, 469);
            this.grbDSDG.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grbDSDG.Name = "grbDSDG";
            this.grbDSDG.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grbDSDG.Size = new System.Drawing.Size(1130, 218);
            this.grbDSDG.TabIndex = 53;
            this.grbDSDG.TabStop = false;
            this.grbDSDG.Text = "Danh Sách Khách Hàng";
            // 
            // dgvDanhSachKhachHang
            // 
            this.dgvDanhSachKhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachKhachHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDG,
            this.colTenDG,
            this.colGioitinh,
            this.colNgaysinh,
            this.colSDT,
            this.colDiachi});
            this.dgvDanhSachKhachHang.Location = new System.Drawing.Point(15, 20);
            this.dgvDanhSachKhachHang.MultiSelect = false;
            this.dgvDanhSachKhachHang.Name = "dgvDanhSachKhachHang";
            this.dgvDanhSachKhachHang.RowHeadersVisible = false;
            this.dgvDanhSachKhachHang.RowHeadersWidth = 51;
            this.dgvDanhSachKhachHang.RowTemplate.Height = 24;
            this.dgvDanhSachKhachHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachKhachHang.Size = new System.Drawing.Size(1260, 192);
            this.dgvDanhSachKhachHang.TabIndex = 0;
            this.dgvDanhSachKhachHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSachKhachHang_CellClick);
            // 
            // colMaDG
            // 
            this.colMaDG.DataPropertyName = "ma_kh";
            this.colMaDG.HeaderText = "Mã Khách Hàng";
            this.colMaDG.MinimumWidth = 6;
            this.colMaDG.Name = "colMaDG";
            this.colMaDG.Width = 125;
            // 
            // colTenDG
            // 
            this.colTenDG.DataPropertyName = "ten_kh";
            this.colTenDG.HeaderText = "Tên Khách Hàng";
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
            // colDiachi
            // 
            this.colDiachi.DataPropertyName = "dia_chi";
            this.colDiachi.HeaderText = "Địa Chỉ";
            this.colDiachi.MinimumWidth = 6;
            this.colDiachi.Name = "colDiachi";
            this.colDiachi.Width = 125;
            // 
            // frmQuanLyKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1388, 768);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.grp);
            this.Controls.Add(this.grpTKDG4);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.btnThemKhachHang);
            this.Controls.Add(this.btnSuaKhachHang);
            this.Controls.Add(this.grbDSDG);
            this.Name = "frmQuanLyKhachHang";
            this.Text = "Quản Lý Khách Hàng";
            this.Load += new System.EventHandler(this.frmQuanLyKhachHang_Load);
            this.grp.ResumeLayout(false);
            this.grp.PerformLayout();
            this.grpTKDG4.ResumeLayout(false);
            this.grpTIMDG4.ResumeLayout(false);
            this.grpTIMDG4.PerformLayout();
            this.grbDSDG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachKhachHang)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.GroupBox grp;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.TextBox txtTenKhachHang;
        private System.Windows.Forms.TextBox txtMaKhachHang;
        private System.Windows.Forms.Label lblSDTDG4;
        private System.Windows.Forms.Label lblDCDG4;
        private System.Windows.Forms.Label lblGTDG4;
        private System.Windows.Forms.Label lblNSDG4;
        private System.Windows.Forms.Label lblTDG4;
        private System.Windows.Forms.Label lblMDG4;
        private System.Windows.Forms.GroupBox grpTKDG4;
        private System.Windows.Forms.GroupBox grpTIMDG4;
        private System.Windows.Forms.ComboBox cboTimKiemKhachHang;
        private System.Windows.Forms.Button btnTimKiemKhachHang;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnThemKhachHang;
        private System.Windows.Forms.Button btnSuaKhachHang;
        private System.Windows.Forms.Button btnLoadDanhSach;
        private System.Windows.Forms.GroupBox grbDSDG;
        private System.Windows.Forms.DataGridView dgvDanhSachKhachHang;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDG;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaysinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiachi;
    }
}