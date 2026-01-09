namespace LoginRegisterWinform
{
    partial class FrmLoginRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHienMatKhau = new Label();
            lblChuyenDangKy = new Label();
            label1 = new Label();
            btnLogin = new Button();
            chkRemember = new CheckBox();
            txtMatKhau = new TextBox();
            lblLoginPass = new Label();
            txtTenDangNhap = new TextBox();
            lblLoginUser = new Label();
            lblLogin = new Label();
            SuspendLayout();
            // 
            // lblHienMatKhau
            // 
            lblHienMatKhau.AutoSize = true;
            lblHienMatKhau.BackColor = Color.White;
            lblHienMatKhau.Cursor = Cursors.Hand;
            lblHienMatKhau.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHienMatKhau.Location = new Point(1306, 549);
            lblHienMatKhau.Name = "lblHienMatKhau";
            lblHienMatKhau.Size = new Size(89, 46);
            lblHienMatKhau.TabIndex = 31;
            lblHienMatKhau.Tag = "link";
            lblHienMatKhau.Text = "Hiện";
            lblHienMatKhau.Click += lblHienMatKhauLogin_Click;
            // 
            // lblChuyenDangKy
            // 
            lblChuyenDangKy.AutoSize = true;
            lblChuyenDangKy.Cursor = Cursors.Hand;
            lblChuyenDangKy.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Underline, GraphicsUnit.Point, 0);
            lblChuyenDangKy.ForeColor = Color.White;
            lblChuyenDangKy.Location = new Point(942, 69);
            lblChuyenDangKy.Name = "lblChuyenDangKy";
            lblChuyenDangKy.Size = new Size(163, 46);
            lblChuyenDangKy.TabIndex = 30;
            lblChuyenDangKy.Text = "ĐĂNG KÝ";
            lblChuyenDangKy.Click += lblChuyenDangKy_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(836, 69);
            label1.Name = "label1";
            label1.Size = new Size(113, 46);
            label1.TabIndex = 29;
            label1.Text = "HOẶC";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(255, 128, 128);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(820, 830);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(322, 124);
            btnLogin.TabIndex = 28;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnDangNhap_Click;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkRemember.ForeColor = Color.White;
            chkRemember.Location = new Point(646, 617);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(328, 50);
            chkRemember.TabIndex = 27;
            chkRemember.Text = "Ghi nhớ đăng nhập";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatKhau.ForeColor = Color.Black;
            txtMatKhau.Location = new Point(646, 546);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(758, 51);
            txtMatKhau.TabIndex = 26;
            // 
            // lblLoginPass
            // 
            lblLoginPass.AutoSize = true;
            lblLoginPass.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoginPass.ForeColor = Color.White;
            lblLoginPass.Location = new Point(646, 474);
            lblLoginPass.Name = "lblLoginPass";
            lblLoginPass.Size = new Size(168, 46);
            lblLoginPass.TabIndex = 25;
            lblLoginPass.Text = "Mật khẩu:";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtTenDangNhap.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDangNhap.ForeColor = Color.Black;
            txtTenDangNhap.Location = new Point(646, 333);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(758, 51);
            txtTenDangNhap.TabIndex = 24;
            // 
            // lblLoginUser
            // 
            lblLoginUser.AutoSize = true;
            lblLoginUser.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoginUser.ForeColor = Color.White;
            lblLoginUser.Location = new Point(646, 284);
            lblLoginUser.Name = "lblLoginUser";
            lblLoginUser.Size = new Size(248, 46);
            lblLoginUser.TabIndex = 23;
            lblLoginUser.Text = "Tên đăng nhập:";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.ForeColor = Color.White;
            lblLogin.Location = new Point(832, 9);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(293, 60);
            lblLogin.TabIndex = 22;
            lblLogin.Text = "ĐĂNG NHẬP";
            // 
            // FrmLoginRegister
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(11, 72, 34);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1902, 1153);
            Controls.Add(lblHienMatKhau);
            Controls.Add(lblChuyenDangKy);
            Controls.Add(label1);
            Controls.Add(btnLogin);
            Controls.Add(chkRemember);
            Controls.Add(txtMatKhau);
            Controls.Add(lblLoginPass);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblLoginUser);
            Controls.Add(lblLogin);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmLoginRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập / Đăng ký";
            WindowState = FormWindowState.Maximized;
            Load += FrmLoginRegister_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblHienMatKhau;
        private Label lblChuyenDangKy;
        private Label label1;
        private Button btnLogin;
        private CheckBox chkRemember;
        private TextBox txtMatKhau;
        private Label lblLoginPass;
        private TextBox txtTenDangNhap;
        private Label lblLoginUser;
        private Label lblLogin;
    }
}
