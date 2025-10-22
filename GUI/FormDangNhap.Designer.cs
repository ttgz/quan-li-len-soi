
namespace GUI
{
    partial class frmDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpDangNhap7 = new System.Windows.Forms.GroupBox();
            this.btnThoat7 = new System.Windows.Forms.Button();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.chkHienThiMK7 = new System.Windows.Forms.CheckBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.txtTenTaiKhoan = new System.Windows.Forms.TextBox();
            this.lblMK7 = new System.Windows.Forms.Label();
            this.lblTaiKhoan7 = new System.Windows.Forms.Label();
            this.picDangNhap7 = new System.Windows.Forms.PictureBox();
            this.lblDangNhap = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.grpDangNhap7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDangNhap7)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.grpDangNhap7);
            this.panel1.Controls.Add(this.picDangNhap7);
            this.panel1.Controls.Add(this.lblDangNhap);
            this.panel1.Location = new System.Drawing.Point(76, 33);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(649, 384);
            this.panel1.TabIndex = 1;
            // 
            // grpDangNhap7
            // 
            this.grpDangNhap7.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.grpDangNhap7.Controls.Add(this.btnThoat7);
            this.grpDangNhap7.Controls.Add(this.btnDangNhap);
            this.grpDangNhap7.Controls.Add(this.chkHienThiMK7);
            this.grpDangNhap7.Controls.Add(this.txtMatKhau);
            this.grpDangNhap7.Controls.Add(this.txtTenTaiKhoan);
            this.grpDangNhap7.Controls.Add(this.lblMK7);
            this.grpDangNhap7.Controls.Add(this.lblTaiKhoan7);
            this.grpDangNhap7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpDangNhap7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDangNhap7.Location = new System.Drawing.Point(185, 68);
            this.grpDangNhap7.Name = "grpDangNhap7";
            this.grpDangNhap7.Size = new System.Drawing.Size(449, 306);
            this.grpDangNhap7.TabIndex = 5;
            this.grpDangNhap7.TabStop = false;
            this.grpDangNhap7.Text = "Đăng Nhập";
            // 
            // btnThoat7
            // 
            this.btnThoat7.BackColor = System.Drawing.Color.Silver;
            this.btnThoat7.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnThoat7.Location = new System.Drawing.Point(223, 211);
            this.btnThoat7.Name = "btnThoat7";
            this.btnThoat7.Size = new System.Drawing.Size(155, 44);
            this.btnThoat7.TabIndex = 8;
            this.btnThoat7.Text = "Thoát";
            this.btnThoat7.UseVisualStyleBackColor = false;
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.Silver;
            this.btnDangNhap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangNhap.Location = new System.Drawing.Point(27, 211);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(155, 44);
            this.btnDangNhap.TabIndex = 7;
            this.btnDangNhap.Text = "Đăng Nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // chkHienThiMK7
            // 
            this.chkHienThiMK7.AutoSize = true;
            this.chkHienThiMK7.Location = new System.Drawing.Point(214, 174);
            this.chkHienThiMK7.Name = "chkHienThiMK7";
            this.chkHienThiMK7.Size = new System.Drawing.Size(170, 24);
            this.chkHienThiMK7.TabIndex = 6;
            this.chkHienThiMK7.Text = "Hiển Thị Mật Khẩu";
            this.chkHienThiMK7.UseVisualStyleBackColor = true;
            this.chkHienThiMK7.CheckedChanged += new System.EventHandler(this.chkHienThiMK7_CheckedChanged);
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(112, 131);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PasswordChar = '*';
            this.txtMatKhau.Size = new System.Drawing.Size(237, 26);
            this.txtMatKhau.TabIndex = 3;
            // 
            // txtTenTaiKhoan
            // 
            this.txtTenTaiKhoan.Location = new System.Drawing.Point(112, 88);
            this.txtTenTaiKhoan.Name = "txtTenTaiKhoan";
            this.txtTenTaiKhoan.Size = new System.Drawing.Size(237, 26);
            this.txtTenTaiKhoan.TabIndex = 2;
            // 
            // lblMK7
            // 
            this.lblMK7.AutoSize = true;
            this.lblMK7.Location = new System.Drawing.Point(23, 131);
            this.lblMK7.Name = "lblMK7";
            this.lblMK7.Size = new System.Drawing.Size(85, 20);
            this.lblMK7.TabIndex = 1;
            this.lblMK7.Text = "Mật Khẩu:";
            // 
            // lblTaiKhoan7
            // 
            this.lblTaiKhoan7.AutoSize = true;
            this.lblTaiKhoan7.Location = new System.Drawing.Point(23, 88);
            this.lblTaiKhoan7.Name = "lblTaiKhoan7";
            this.lblTaiKhoan7.Size = new System.Drawing.Size(89, 20);
            this.lblTaiKhoan7.TabIndex = 0;
            this.lblTaiKhoan7.Text = "Tài Khoản:";
            // 
            // picDangNhap7
            // 
            this.picDangNhap7.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.picDangNhap7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picDangNhap7.Image = ((System.Drawing.Image)(resources.GetObject("picDangNhap7.Image")));
            this.picDangNhap7.Location = new System.Drawing.Point(12, 68);
            this.picDangNhap7.Name = "picDangNhap7";
            this.picDangNhap7.Size = new System.Drawing.Size(167, 306);
            this.picDangNhap7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDangNhap7.TabIndex = 4;
            this.picDangNhap7.TabStop = false;
            // 
            // lblDangNhap
            // 
            this.lblDangNhap.BackColor = System.Drawing.Color.SlateBlue;
            this.lblDangNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDangNhap.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDangNhap.ForeColor = System.Drawing.Color.Yellow;
            this.lblDangNhap.Location = new System.Drawing.Point(0, 0);
            this.lblDangNhap.Name = "lblDangNhap";
            this.lblDangNhap.Size = new System.Drawing.Size(645, 49);
            this.lblDangNhap.TabIndex = 3;
            this.lblDangNhap.Text = "HỆ THỐNG QUẢN LÝ LEN SỢI";
            this.lblDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDangNhap.Click += new System.EventHandler(this.lblDangNhap_Click);
            // 
            // frmDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1049, 684);
            this.Controls.Add(this.panel1);
            this.Name = "frmDangNhap";
            this.Text = "Đăng Nhập";
            this.Load += new System.EventHandler(this.FormDangNhap_Load);
            this.panel1.ResumeLayout(false);
            this.grpDangNhap7.ResumeLayout(false);
            this.grpDangNhap7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDangNhap7)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox grpDangNhap7;
        private System.Windows.Forms.Button btnThoat7;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.CheckBox chkHienThiMK7;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtTenTaiKhoan;
        private System.Windows.Forms.Label lblMK7;
        private System.Windows.Forms.Label lblTaiKhoan7;
        private System.Windows.Forms.PictureBox picDangNhap7;
        private System.Windows.Forms.Label lblDangNhap;
    }
}

