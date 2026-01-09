namespace LoginRegisterWinform
{
    partial class FrmHoiDongDanhGia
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
            pnlTop = new Panel();
            lblTitle = new Label();
            pnlLeft = new Panel();
            btnThanhVien = new Button();
            btnKetQuaDanhGia = new Button();
            btnHoiDong = new Button();
            pnlContent = new Panel();
            pnlTop.SuspendLayout();
            pnlLeft.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(11, 72, 34);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1281, 110);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(221, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(933, 81);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ HỘI ĐỒNG ĐÁNH GIÁ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(11, 72, 34);
            pnlLeft.Controls.Add(btnThanhVien);
            pnlLeft.Controls.Add(btnKetQuaDanhGia);
            pnlLeft.Controls.Add(btnHoiDong);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Font = new Font("Segoe UI", 10F);
            pnlLeft.Location = new Point(0, 110);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(316, 1065);
            pnlLeft.TabIndex = 1;
            // 
            // btnThanhVien
            // 
            btnThanhVien.FlatStyle = FlatStyle.Flat;
            btnThanhVien.Font = new Font("Segoe UI", 13.8F);
            btnThanhVien.ForeColor = Color.White;
            btnThanhVien.Location = new Point(3, 356);
            btnThanhVien.Name = "btnThanhVien";
            btnThanhVien.Padding = new Padding(15);
            btnThanhVien.Size = new Size(307, 99);
            btnThanhVien.TabIndex = 1;
            btnThanhVien.Text = "👥 Thành viên hội đồng";
            btnThanhVien.TextAlign = ContentAlignment.MiddleLeft;
            btnThanhVien.UseVisualStyleBackColor = true;
            btnThanhVien.Click += button1_Click;
            // 
            // btnKetQuaDanhGia
            // 
            btnKetQuaDanhGia.FlatStyle = FlatStyle.Flat;
            btnKetQuaDanhGia.Font = new Font("Segoe UI", 13.8F);
            btnKetQuaDanhGia.ForeColor = Color.White;
            btnKetQuaDanhGia.Location = new Point(3, 725);
            btnKetQuaDanhGia.Name = "btnKetQuaDanhGia";
            btnKetQuaDanhGia.Padding = new Padding(15);
            btnKetQuaDanhGia.Size = new Size(307, 99);
            btnKetQuaDanhGia.TabIndex = 2;
            btnKetQuaDanhGia.Text = "Kết quả đánh giá";
            btnKetQuaDanhGia.TextAlign = ContentAlignment.MiddleLeft;
            btnKetQuaDanhGia.UseVisualStyleBackColor = true;
            btnKetQuaDanhGia.Click += btnDanhGia_Click;
            // 
            // btnHoiDong
            // 
            btnHoiDong.FlatStyle = FlatStyle.Flat;
            btnHoiDong.Font = new Font("Segoe UI", 13.8F);
            btnHoiDong.ForeColor = Color.White;
            btnHoiDong.Location = new Point(3, 55);
            btnHoiDong.Name = "btnHoiDong";
            btnHoiDong.Padding = new Padding(15);
            btnHoiDong.Size = new Size(307, 99);
            btnHoiDong.TabIndex = 0;
            btnHoiDong.Text = "📋 Danh sách hội đồng";
            btnHoiDong.TextAlign = ContentAlignment.MiddleLeft;
            btnHoiDong.UseVisualStyleBackColor = true;
            btnHoiDong.Click += btnHoiDong_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(316, 110);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(965, 1065);
            pnlContent.TabIndex = 2;
            // 
            // FrmHoiDongDanhGia
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1281, 1175);
            Controls.Add(pnlContent);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmHoiDongDanhGia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmHoiDongDanhGia";
            WindowState = FormWindowState.Maximized;
            Load += FrmHoiDongDanhGia_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlLeft.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTitle;
        private Panel pnlLeft;
        private Button btnHoiDong;
        private Panel pnlContent;
        private Button btnThanhVien;
        private Button btnKetQuaDanhGia;
    }
}