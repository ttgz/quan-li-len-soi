
namespace GUI
{
    partial class frmDoiMatKhau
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTenTK5 = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblNhapmkDG5 = new System.Windows.Forms.Label();
            this.btnDoiMatKhau = new System.Windows.Forms.Button();
            this.lblNhapMKMoi5 = new System.Windows.Forms.Label();
            this.chkMatKhauMoi = new System.Windows.Forms.CheckBox();
            this.lblNhapLaiMKMOI5 = new System.Windows.Forms.Label();
            this.txtTenTaiKhoan = new System.Windows.Forms.TextBox();
            this.chkXemMatKhau = new System.Windows.Forms.CheckBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.txtXacNhanMatKhauMoi = new System.Windows.Forms.TextBox();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.tolThongtindmkdg = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblTenTK5);
            this.panel1.Controls.Add(this.btnThoat);
            this.panel1.Controls.Add(this.lblNhapmkDG5);
            this.panel1.Controls.Add(this.btnDoiMatKhau);
            this.panel1.Controls.Add(this.lblNhapMKMoi5);
            this.panel1.Controls.Add(this.chkMatKhauMoi);
            this.panel1.Controls.Add(this.lblNhapLaiMKMOI5);
            this.panel1.Controls.Add(this.txtTenTaiKhoan);
            this.panel1.Controls.Add(this.chkXemMatKhau);
            this.panel1.Controls.Add(this.txtMatKhau);
            this.panel1.Controls.Add(this.txtXacNhanMatKhauMoi);
            this.panel1.Controls.Add(this.txtMatKhauMoi);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(706, 448);
            this.panel1.TabIndex = 14;
            // 
            // lblTenTK5
            // 
            this.lblTenTK5.AutoSize = true;
            this.lblTenTK5.Location = new System.Drawing.Point(115, 35);
            this.lblTenTK5.Name = "lblTenTK5";
            this.lblTenTK5.Size = new System.Drawing.Size(122, 20);
            this.lblTenTK5.TabIndex = 0;
            this.lblTenTK5.Text = "Tên Tài Khoản:";
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Silver;
            this.btnThoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThoat.Location = new System.Drawing.Point(352, 246);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(174, 52);
            this.btnThoat.TabIndex = 12;
            this.btnThoat.Text = "Thoát";
            this.tolThongtindmkdg.SetToolTip(this.btnThoat, "Thoát");
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblNhapmkDG5
            // 
            this.lblNhapmkDG5.AutoSize = true;
            this.lblNhapmkDG5.Location = new System.Drawing.Point(108, 83);
            this.lblNhapmkDG5.Name = "lblNhapmkDG5";
            this.lblNhapmkDG5.Size = new System.Drawing.Size(129, 20);
            this.lblNhapmkDG5.TabIndex = 2;
            this.lblNhapmkDG5.Text = "Nhập Mật Khẩu:";
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.BackColor = System.Drawing.Color.Silver;
            this.btnDoiMatKhau.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(135, 246);
            this.btnDoiMatKhau.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(174, 52);
            this.btnDoiMatKhau.TabIndex = 11;
            this.btnDoiMatKhau.Text = "Đổi Mật Khẩu";
            this.tolThongtindmkdg.SetToolTip(this.btnDoiMatKhau, "Chứ năng thay đổi mật khẩu cho nhân viên");
            this.btnDoiMatKhau.UseVisualStyleBackColor = false;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);
            // 
            // lblNhapMKMoi5
            // 
            this.lblNhapMKMoi5.AutoSize = true;
            this.lblNhapMKMoi5.Location = new System.Drawing.Point(75, 139);
            this.lblNhapMKMoi5.Name = "lblNhapMKMoi5";
            this.lblNhapMKMoi5.Size = new System.Drawing.Size(161, 20);
            this.lblNhapMKMoi5.TabIndex = 5;
            this.lblNhapMKMoi5.Text = "Nhập Mật Khẩu Mới:";
            // 
            // chkMatKhauMoi
            // 
            this.chkMatKhauMoi.AutoSize = true;
            this.chkMatKhauMoi.Location = new System.Drawing.Point(505, 194);
            this.chkMatKhauMoi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chkMatKhauMoi.Name = "chkMatKhauMoi";
            this.chkMatKhauMoi.Size = new System.Drawing.Size(65, 24);
            this.chkMatKhauMoi.TabIndex = 10;
            this.chkMatKhauMoi.Text = "Xem";
            this.chkMatKhauMoi.UseVisualStyleBackColor = true;
            this.chkMatKhauMoi.CheckedChanged += new System.EventHandler(this.chkMatKhauMoi_CheckedChanged);
            // 
            // lblNhapLaiMKMOI5
            // 
            this.lblNhapLaiMKMOI5.AutoSize = true;
            this.lblNhapLaiMKMOI5.Location = new System.Drawing.Point(49, 194);
            this.lblNhapLaiMKMOI5.Name = "lblNhapLaiMKMOI5";
            this.lblNhapLaiMKMOI5.Size = new System.Drawing.Size(189, 20);
            this.lblNhapLaiMKMOI5.TabIndex = 8;
            this.lblNhapLaiMKMOI5.Text = "Nhập Lại Mật Khẩu Mới:";
            // 
            // txtTenTaiKhoan
            // 
            this.txtTenTaiKhoan.Location = new System.Drawing.Point(266, 35);
            this.txtTenTaiKhoan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenTaiKhoan.Name = "txtTenTaiKhoan";
            this.txtTenTaiKhoan.Size = new System.Drawing.Size(217, 26);
            this.txtTenTaiKhoan.TabIndex = 1;
            // 
            // chkXemMatKhau
            // 
            this.chkXemMatKhau.AutoSize = true;
            this.chkXemMatKhau.Location = new System.Drawing.Point(514, 83);
            this.chkXemMatKhau.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chkXemMatKhau.Name = "chkXemMatKhau";
            this.chkXemMatKhau.Size = new System.Drawing.Size(65, 24);
            this.chkXemMatKhau.TabIndex = 4;
            this.chkXemMatKhau.Text = "Xem";
            this.chkXemMatKhau.UseVisualStyleBackColor = true;
            this.chkXemMatKhau.CheckedChanged += new System.EventHandler(this.chkXemMatKhau_CheckedChanged);
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(266, 80);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PasswordChar = '*';
            this.txtMatKhau.Size = new System.Drawing.Size(217, 26);
            this.txtMatKhau.TabIndex = 3;
            // 
            // txtXacNhanMatKhauMoi
            // 
            this.txtXacNhanMatKhauMoi.Location = new System.Drawing.Point(266, 188);
            this.txtXacNhanMatKhauMoi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtXacNhanMatKhauMoi.Name = "txtXacNhanMatKhauMoi";
            this.txtXacNhanMatKhauMoi.PasswordChar = '*';
            this.txtXacNhanMatKhauMoi.Size = new System.Drawing.Size(217, 26);
            this.txtXacNhanMatKhauMoi.TabIndex = 9;
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.Location = new System.Drawing.Point(266, 133);
            this.txtMatKhauMoi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.PasswordChar = '*';
            this.txtMatKhauMoi.Size = new System.Drawing.Size(217, 26);
            this.txtMatKhauMoi.TabIndex = 6;
            // 
            // frmDoiMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 447);
            this.Controls.Add(this.panel1);
            this.Name = "frmDoiMatKhau";
            this.Text = "Đổi Mật Khẩu";
            this.Load += new System.EventHandler(this.FormDoiMatKhau_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTenTK5;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.ToolTip tolThongtindmkdg;
        private System.Windows.Forms.Label lblNhapmkDG5;
        private System.Windows.Forms.Button btnDoiMatKhau;
        private System.Windows.Forms.Label lblNhapMKMoi5;
        private System.Windows.Forms.CheckBox chkMatKhauMoi;
        private System.Windows.Forms.Label lblNhapLaiMKMOI5;
        private System.Windows.Forms.TextBox txtTenTaiKhoan;
        private System.Windows.Forms.CheckBox chkXemMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
    }
}