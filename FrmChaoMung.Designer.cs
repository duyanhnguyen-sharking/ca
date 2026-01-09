namespace LoginRegisterWinform
{
    partial class FrmChaoMung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmChaoMung));
            pnlHeader = new Panel();
            pnlLogoBg = new Panel();
            label1 = new Label();
            pnlBody = new Panel();
            pnlRight = new Panel();
            pnlLoginBox = new Panel();
            lblQuenMatKhau = new Label();
            lblDangNhap = new Label();
            label9 = new Label();
            lbliconLogin = new Label();
            lblActionTitle = new Label();
            pnlLeft = new Panel();
            label12 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlLoginBox.SuspendLayout();
            pnlLeft.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(27, 94, 32);
            pnlHeader.Controls.Add(pnlLogoBg);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1902, 121);
            pnlHeader.TabIndex = 0;
            // 
            // pnlLogoBg
            // 
            pnlLogoBg.BackgroundImage = (Image)resources.GetObject("pnlLogoBg.BackgroundImage");
            pnlLogoBg.BackgroundImageLayout = ImageLayout.Stretch;
            pnlLogoBg.Location = new Point(0, 0);
            pnlLogoBg.Name = "pnlLogoBg";
            pnlLogoBg.Size = new Size(155, 121);
            pnlLogoBg.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 43.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(146, 9);
            label1.Name = "label1";
            label1.Size = new Size(1642, 98);
            label1.TabIndex = 0;
            label1.Text = "HỆ THỐNG QUẢN LÝ NGHIÊN CỨU KHOA HỌC";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlRight);
            pnlBody.Controls.Add(pnlLeft);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 121);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(1902, 1032);
            pnlBody.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.AutoSize = true;
            pnlRight.BackColor = Color.FromArgb(245, 247, 250);
            pnlRight.Controls.Add(pnlLoginBox);
            pnlRight.Controls.Add(lblActionTitle);
            pnlRight.Cursor = Cursors.Hand;
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(680, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1222, 1032);
            pnlRight.TabIndex = 1;
            // 
            // pnlLoginBox
            // 
            pnlLoginBox.Controls.Add(lblQuenMatKhau);
            pnlLoginBox.Controls.Add(lblDangNhap);
            pnlLoginBox.Controls.Add(label9);
            pnlLoginBox.Controls.Add(lbliconLogin);
            pnlLoginBox.Location = new Point(33, 99);
            pnlLoginBox.Name = "pnlLoginBox";
            pnlLoginBox.Size = new Size(1000, 400);
            pnlLoginBox.TabIndex = 1;
            pnlLoginBox.Click += pnlLoginBox_Click;
            pnlLoginBox.Paint += pnlLoginBox_Paint;
            // 
            // lblQuenMatKhau
            // 
            lblQuenMatKhau.AutoSize = true;
            lblQuenMatKhau.Font = new Font("Segoe UI Emoji", 22.2F, FontStyle.Underline, GraphicsUnit.Point, 0);
            lblQuenMatKhau.Location = new Point(300, 247);
            lblQuenMatKhau.Name = "lblQuenMatKhau";
            lblQuenMatKhau.Size = new Size(282, 49);
            lblQuenMatKhau.TabIndex = 2;
            lblQuenMatKhau.Text = "Quên mật khẩu";
            lblQuenMatKhau.Click += lblQuenMatKhau_Click;
            // 
            // lblDangNhap
            // 
            lblDangNhap.AutoSize = true;
            lblDangNhap.Cursor = Cursors.Hand;
            lblDangNhap.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDangNhap.Location = new Point(396, 45);
            lblDangNhap.Name = "lblDangNhap";
            lblDangNhap.Size = new Size(454, 62);
            lblDangNhap.TabIndex = 3;
            lblDangNhap.Text = "ĐĂNG NHẬP NGAY";
            lblDangNhap.Click += lblDangNhap_Click;
            lblDangNhap.MouseEnter += lblDangNhap_MouseEnter;
            lblDangNhap.MouseLeave += lblDangNhap_MouseLeave;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(396, 160);
            label9.Name = "label9";
            label9.Size = new Size(442, 41);
            label9.TabIndex = 2;
            label9.Text = "Dành cho người đã có tài khoản";
            // 
            // lbliconLogin
            // 
            lbliconLogin.AutoSize = true;
            lbliconLogin.Font = new Font("Segoe UI Emoji", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbliconLogin.Location = new Point(283, 30);
            lbliconLogin.Name = "lbliconLogin";
            lbliconLogin.Size = new Size(116, 80);
            lbliconLogin.TabIndex = 0;
            lbliconLogin.Text = "🔐";
            // 
            // lblActionTitle
            // 
            lblActionTitle.AutoSize = true;
            lblActionTitle.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActionTitle.Location = new Point(305, 15);
            lblActionTitle.Name = "lblActionTitle";
            lblActionTitle.Size = new Size(728, 81);
            lblActionTitle.TabIndex = 0;
            lblActionTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(11, 72, 34);
            pnlLeft.Controls.Add(label12);
            pnlLeft.Controls.Add(label7);
            pnlLeft.Controls.Add(label6);
            pnlLeft.Controls.Add(label5);
            pnlLeft.Controls.Add(label4);
            pnlLeft.Controls.Add(label3);
            pnlLeft.Controls.Add(label2);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(680, 1032);
            pnlLeft.TabIndex = 0;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ButtonHighlight;
            label12.Location = new Point(17, 992);
            label12.Name = "label12";
            label12.Size = new Size(516, 31);
            label12.TabIndex = 6;
            label12.Text = "© 2025 – Hệ thống Quản lý Nghiên cứu Khoa học";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 28.2F);
            label7.ForeColor = Color.White;
            label7.Location = new Point(13, 568);
            label7.Name = "label7";
            label7.Size = new Size(472, 62);
            label7.TabIndex = 5;
            label7.Text = "• Thống kê – báo cáo";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 28.2F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(17, 461);
            label6.Name = "label6";
            label6.Size = new Size(593, 62);
            label6.TabIndex = 4;
            label6.Text = "• Quản lý bài báo khoa học";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 28.2F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(13, 336);
            label5.Name = "label5";
            label5.Size = new Size(656, 62);
            label5.TabIndex = 3;
            label5.Text = "• Quản lý giảng viên, sinh viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 144);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 28.2F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(13, 214);
            label3.Name = "label3";
            label3.Size = new Size(597, 62);
            label3.TabIndex = 1;
            label3.Text = "• Quản lý đề tài nghiên cứu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 28.2F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 34);
            label2.Name = "label2";
            label2.Size = new Size(653, 124);
            label2.TabIndex = 0;
            label2.Text = "Quản lý nghiên cứu khoa học \r\nmột cách hiện đại và hiệu quả\r\n";
            // 
            // FrmChaoMung
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 1153);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmChaoMung";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmChaoMung";
            WindowState = FormWindowState.Maximized;
            Load += FrmChaoMung_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlLoginBox.ResumeLayout(false);
            pnlLoginBox.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Panel pnlBody;
        private Panel pnlLeft;
        private Label label2;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Panel pnlRight;
        private Panel pnlLoginBox;
        private Label lbliconLogin;
        private Label lblActionTitle;
        private Label label9;
        private Label label12;
        private PictureBox Logo;
        private Panel pnlLogoBg;
        private Label lblDangNhap;
        private Label lblQuenMatKhau;
    }
}