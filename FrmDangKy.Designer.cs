namespace LoginRegisterWinform
{
    partial class FrmDangKy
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
            lblDangKy = new Label();
            lblTenDangNhapDK = new Label();
            txtTenDangNhapDK = new TextBox();
            txtMatKhauDK = new TextBox();
            lblMatKhauDK = new Label();
            btnDangKy = new Button();
            label1 = new Label();
            lblHienMatKhauDK = new Label();
            SuspendLayout();
            // 
            // lblDangKy
            // 
            lblDangKy.AutoSize = true;
            lblDangKy.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDangKy.ForeColor = Color.White;
            lblDangKy.Location = new Point(202, 23);
            lblDangKy.Name = "lblDangKy";
            lblDangKy.Size = new Size(151, 41);
            lblDangKy.TabIndex = 0;
            lblDangKy.Text = "ĐĂNG KÝ";
            // 
            // lblTenDangNhapDK
            // 
            lblTenDangNhapDK.AutoSize = true;
            lblTenDangNhapDK.ForeColor = Color.White;
            lblTenDangNhapDK.Location = new Point(92, 114);
            lblTenDangNhapDK.Name = "lblTenDangNhapDK";
            lblTenDangNhapDK.Size = new Size(160, 23);
            lblTenDangNhapDK.TabIndex = 1;
            lblTenDangNhapDK.Text = "Tạo tên đăng nhập:";
            // 
            // txtTenDangNhapDK
            // 
            txtTenDangNhapDK.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDangNhapDK.ForeColor = Color.Black;
            txtTenDangNhapDK.Location = new Point(92, 160);
            txtTenDangNhapDK.Name = "txtTenDangNhapDK";
            txtTenDangNhapDK.Size = new Size(326, 31);
            txtTenDangNhapDK.TabIndex = 2;
            // 
            // txtMatKhauDK
            // 
            txtMatKhauDK.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatKhauDK.Location = new Point(92, 283);
            txtMatKhauDK.Name = "txtMatKhauDK";
            txtMatKhauDK.PasswordChar = '*';
            txtMatKhauDK.Size = new Size(326, 31);
            txtMatKhauDK.TabIndex = 4;
            // 
            // lblMatKhauDK
            // 
            lblMatKhauDK.AutoSize = true;
            lblMatKhauDK.ForeColor = Color.White;
            lblMatKhauDK.Location = new Point(92, 237);
            lblMatKhauDK.Name = "lblMatKhauDK";
            lblMatKhauDK.Size = new Size(86, 23);
            lblMatKhauDK.TabIndex = 3;
            lblMatKhauDK.Text = "Mật khẩu:";
            // 
            // btnDangKy
            // 
            btnDangKy.BackColor = Color.FromArgb(255, 128, 128);
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(202, 379);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(151, 55);
            btnDangKy.TabIndex = 5;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(324, 255);
            label1.Name = "label1";
            label1.Size = new Size(0, 23);
            label1.TabIndex = 6;
            // 
            // lblHienMatKhauDK
            // 
            lblHienMatKhauDK.AutoSize = true;
            lblHienMatKhauDK.BackColor = Color.White;
            lblHienMatKhauDK.Cursor = Cursors.Hand;
            lblHienMatKhauDK.Location = new Point(373, 288);
            lblHienMatKhauDK.Name = "lblHienMatKhauDK";
            lblHienMatKhauDK.Size = new Size(45, 23);
            lblHienMatKhauDK.TabIndex = 10;
            lblHienMatKhauDK.Tag = "link";
            lblHienMatKhauDK.Text = "Hiện";
            lblHienMatKhauDK.Click += lblHienMatKhauDK_Click;
            // 
            // FrmDangKy
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 72, 34);
            ClientSize = new Size(536, 549);
            Controls.Add(lblHienMatKhauDK);
            Controls.Add(label1);
            Controls.Add(btnDangKy);
            Controls.Add(txtMatKhauDK);
            Controls.Add(lblMatKhauDK);
            Controls.Add(txtTenDangNhapDK);
            Controls.Add(lblTenDangNhapDK);
            Controls.Add(lblDangKy);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FrmDangKy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký tài khoản";
            Load += FrmDangKy_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDangKy;
        private Label lblTenDangNhapDK;
        private TextBox txtTenDangNhapDK;
        private TextBox txtMatKhauDK;
        private Label lblMatKhauDK;
        private Button btnDangKy;
        private Label label1;
        private Label lblHienMatKhauDK;
    }
}