namespace LoginRegisterWinform
{
    partial class DeTaiNCKH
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
            pnlHeader = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            pnlInfo = new Panel();
            btnCapNhat = new Button();
            btnHuy = new Button();
            btnThem = new Button();
            txtTongGio = new TextBox();
            label11 = new Label();
            btnXoa = new Button();
            txtSoQD = new TextBox();
            label10 = new Label();
            numThoiGian = new NumericUpDown();
            label9 = new Label();
            cbCapNhiemVu = new ComboBox();
            label8 = new Label();
            numNam = new NumericUpDown();
            label7 = new Label();
            numThang = new NumericUpDown();
            label6 = new Label();
            cbChuNhiem = new ComboBox();
            label5 = new Label();
            txtDonVi = new TextBox();
            label4 = new Label();
            txtTenDeTai = new TextBox();
            label3 = new Label();
            txtMaDT = new TextBox();
            label2 = new Label();
            pnlForm = new Panel();
            dgvDeTai = new DataGridView();
            colMaDT = new DataGridViewTextBoxColumn();
            colTenDT = new DataGridViewTextBoxColumn();
            colDonViChuTri = new DataGridViewTextBoxColumn();
            colChuNhiemDT = new DataGridViewTextBoxColumn();
            colThangDangKi = new DataGridViewTextBoxColumn();
            colNamDangKi = new DataGridViewTextBoxColumn();
            colCapNhiemVu = new DataGridViewTextBoxColumn();
            colThoiGianThucHien = new DataGridViewTextBoxColumn();
            colSoQuyetDinh = new DataGridViewTextBoxColumn();
            colTongGioKhoaHoc = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            panel1.SuspendLayout();
            pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiGian).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeTai).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(27, 94, 32);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1281, 118);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(320, 31);
            label1.Name = "label1";
            label1.Size = new Size(572, 38);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ ĐỀ TÀI NGHIÊN CỨU KHOA HỌC";
            // 
            // panel1
            // 
            panel1.Controls.Add(pnlInfo);
            panel1.Controls.Add(pnlForm);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 118);
            panel1.Name = "panel1";
            panel1.Size = new Size(1281, 704);
            panel1.TabIndex = 1;
            // 
            // pnlInfo
            // 
            pnlInfo.BackColor = Color.White;
            pnlInfo.Controls.Add(btnCapNhat);
            pnlInfo.Controls.Add(btnHuy);
            pnlInfo.Controls.Add(btnThem);
            pnlInfo.Controls.Add(txtTongGio);
            pnlInfo.Controls.Add(label11);
            pnlInfo.Controls.Add(btnXoa);
            pnlInfo.Controls.Add(txtSoQD);
            pnlInfo.Controls.Add(label10);
            pnlInfo.Controls.Add(numThoiGian);
            pnlInfo.Controls.Add(label9);
            pnlInfo.Controls.Add(cbCapNhiemVu);
            pnlInfo.Controls.Add(label8);
            pnlInfo.Controls.Add(numNam);
            pnlInfo.Controls.Add(label7);
            pnlInfo.Controls.Add(numThang);
            pnlInfo.Controls.Add(label6);
            pnlInfo.Controls.Add(cbChuNhiem);
            pnlInfo.Controls.Add(label5);
            pnlInfo.Controls.Add(txtDonVi);
            pnlInfo.Controls.Add(label4);
            pnlInfo.Controls.Add(txtTenDeTai);
            pnlInfo.Controls.Add(label3);
            pnlInfo.Controls.Add(txtMaDT);
            pnlInfo.Controls.Add(label2);
            pnlInfo.Dock = DockStyle.Fill;
            pnlInfo.Location = new Point(578, 0);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Padding = new Padding(10);
            pnlInfo.Size = new Size(703, 704);
            pnlInfo.TabIndex = 2;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(128, 255, 128);
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Location = new Point(227, 613);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(87, 29);
            btnCapNhat.TabIndex = 14;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(255, 224, 192);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Location = new Point(500, 613);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(87, 29);
            btnHuy.TabIndex = 13;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(128, 255, 128);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Location = new Point(87, 613);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(87, 29);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtTongGio
            // 
            txtTongGio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTongGio.Location = new Point(309, 546);
            txtTongGio.Name = "txtTongGio";
            txtTongGio.Size = new Size(333, 38);
            txtTongGio.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(6, 546);
            label11.Name = "label11";
            label11.Size = new Size(281, 41);
            label11.TabIndex = 10;
            label11.Text = "Tổng giờ khoa học";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.ButtonHighlight;
            btnXoa.Location = new Point(366, 613);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(87, 29);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtSoQD
            // 
            txtSoQD.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoQD.Location = new Point(241, 485);
            txtSoQD.Name = "txtSoQD";
            txtSoQD.Size = new Size(444, 38);
            txtSoQD.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(10, 480);
            label10.Name = "label10";
            label10.Size = new Size(214, 41);
            label10.TabIndex = 9;
            label10.Text = "Số quyết định";
            // 
            // numThoiGian
            // 
            numThoiGian.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numThoiGian.Location = new Point(288, 426);
            numThoiGian.Name = "numThoiGian";
            numThoiGian.Size = new Size(362, 38);
            numThoiGian.TabIndex = 9;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(10, 420);
            label9.Name = "label9";
            label9.Size = new Size(271, 41);
            label9.TabIndex = 8;
            label9.Text = "Thời gian (Tháng)";
            // 
            // cbCapNhiemVu
            // 
            cbCapNhiemVu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCapNhiemVu.FormattingEnabled = true;
            cbCapNhiemVu.Location = new Point(226, 367);
            cbCapNhiemVu.Name = "cbCapNhiemVu";
            cbCapNhiemVu.Size = new Size(427, 39);
            cbCapNhiemVu.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(10, 362);
            label8.Name = "label8";
            label8.Size = new Size(210, 41);
            label8.TabIndex = 7;
            label8.Text = "Cấp nhiệm vụ";
            // 
            // numNam
            // 
            numNam.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numNam.Location = new Point(223, 309);
            numNam.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(426, 38);
            numNam.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(10, 303);
            label7.Name = "label7";
            label7.Size = new Size(199, 41);
            label7.TabIndex = 6;
            label7.Text = "Năm đăng kí";
            // 
            // numThang
            // 
            numThang.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numThang.Location = new Point(247, 250);
            numThang.Name = "numThang";
            numThang.Size = new Size(402, 38);
            numThang.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(10, 244);
            label6.Name = "label6";
            label6.Size = new Size(221, 41);
            label6.TabIndex = 5;
            label6.Text = "Tháng đăng kí";
            // 
            // cbChuNhiem
            // 
            cbChuNhiem.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbChuNhiem.FormattingEnabled = true;
            cbChuNhiem.Location = new Point(279, 199);
            cbChuNhiem.Name = "cbChuNhiem";
            cbChuNhiem.Size = new Size(370, 39);
            cbChuNhiem.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 194);
            label5.Name = "label5";
            label5.Size = new Size(257, 41);
            label5.TabIndex = 4;
            label5.Text = "Chủ nhiệm đề tài";
            // 
            // txtDonVi
            // 
            txtDonVi.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDonVi.Location = new Point(221, 141);
            txtDonVi.Name = "txtDonVi";
            txtDonVi.Size = new Size(427, 38);
            txtDonVi.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 136);
            label4.Name = "label4";
            label4.Size = new Size(209, 41);
            label4.TabIndex = 3;
            label4.Text = "Đơn vị chủ trì";
            // 
            // txtTenDeTai
            // 
            txtTenDeTai.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDeTai.Location = new Point(169, 82);
            txtTenDeTai.Name = "txtTenDeTai";
            txtTenDeTai.Size = new Size(473, 38);
            txtTenDeTai.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 77);
            label3.Name = "label3";
            label3.Size = new Size(155, 41);
            label3.TabIndex = 2;
            label3.Text = "Tên đề tài";
            // 
            // txtMaDT
            // 
            txtMaDT.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaDT.Location = new Point(167, 16);
            txtMaDT.Name = "txtMaDT";
            txtMaDT.Size = new Size(473, 38);
            txtMaDT.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 11);
            label2.Name = "label2";
            label2.Size = new Size(151, 41);
            label2.TabIndex = 0;
            label2.Text = "Mã đề tài";
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(dgvDeTai);
            pnlForm.Dock = DockStyle.Left;
            pnlForm.Location = new Point(0, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(11);
            pnlForm.Size = new Size(578, 704);
            pnlForm.TabIndex = 1;
            // 
            // dgvDeTai
            // 
            dgvDeTai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeTai.BackgroundColor = Color.White;
            dgvDeTai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeTai.Columns.AddRange(new DataGridViewColumn[] { colMaDT, colTenDT, colDonViChuTri, colChuNhiemDT, colThangDangKi, colNamDangKi, colCapNhiemVu, colThoiGianThucHien, colSoQuyetDinh, colTongGioKhoaHoc });
            dgvDeTai.Dock = DockStyle.Fill;
            dgvDeTai.Location = new Point(11, 11);
            dgvDeTai.Name = "dgvDeTai";
            dgvDeTai.ReadOnly = true;
            dgvDeTai.RowHeadersWidth = 51;
            dgvDeTai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeTai.Size = new Size(556, 682);
            dgvDeTai.TabIndex = 1;
            dgvDeTai.CellClick += dgvDeTai_CellClick;
            // 
            // colMaDT
            // 
            colMaDT.DataPropertyName = "MaDT";
            colMaDT.HeaderText = "Mã đề tài";
            colMaDT.MinimumWidth = 6;
            colMaDT.Name = "colMaDT";
            colMaDT.ReadOnly = true;
            // 
            // colTenDT
            // 
            colTenDT.DataPropertyName = "TenDeTai";
            colTenDT.HeaderText = "Tên đề tài";
            colTenDT.MinimumWidth = 6;
            colTenDT.Name = "colTenDT";
            colTenDT.ReadOnly = true;
            // 
            // colDonViChuTri
            // 
            colDonViChuTri.DataPropertyName = "DonViChuTri";
            colDonViChuTri.HeaderText = "Đơn vị chủ trì";
            colDonViChuTri.MinimumWidth = 6;
            colDonViChuTri.Name = "colDonViChuTri";
            colDonViChuTri.ReadOnly = true;
            // 
            // colChuNhiemDT
            // 
            colChuNhiemDT.DataPropertyName = "ChuNhiemDT";
            colChuNhiemDT.HeaderText = "Chủ nhiệm đề tài";
            colChuNhiemDT.MinimumWidth = 6;
            colChuNhiemDT.Name = "colChuNhiemDT";
            colChuNhiemDT.ReadOnly = true;
            colChuNhiemDT.Visible = false;
            // 
            // colThangDangKi
            // 
            colThangDangKi.DataPropertyName = "ThangDangKy";
            colThangDangKi.HeaderText = "Tháng đăng kí";
            colThangDangKi.MinimumWidth = 6;
            colThangDangKi.Name = "colThangDangKi";
            colThangDangKi.ReadOnly = true;
            colThangDangKi.Visible = false;
            // 
            // colNamDangKi
            // 
            colNamDangKi.DataPropertyName = "NamDangKy";
            colNamDangKi.HeaderText = "Năm đăng kí";
            colNamDangKi.MinimumWidth = 6;
            colNamDangKi.Name = "colNamDangKi";
            colNamDangKi.ReadOnly = true;
            colNamDangKi.Visible = false;
            // 
            // colCapNhiemVu
            // 
            colCapNhiemVu.DataPropertyName = "CapNhiemVu";
            colCapNhiemVu.HeaderText = "Cấp nhiệm vụ";
            colCapNhiemVu.MinimumWidth = 6;
            colCapNhiemVu.Name = "colCapNhiemVu";
            colCapNhiemVu.ReadOnly = true;
            colCapNhiemVu.Visible = false;
            // 
            // colThoiGianThucHien
            // 
            colThoiGianThucHien.DataPropertyName = "ThoiGianThucHien";
            colThoiGianThucHien.HeaderText = "Thời gian thực hiện";
            colThoiGianThucHien.MinimumWidth = 6;
            colThoiGianThucHien.Name = "colThoiGianThucHien";
            colThoiGianThucHien.ReadOnly = true;
            colThoiGianThucHien.Visible = false;
            // 
            // colSoQuyetDinh
            // 
            colSoQuyetDinh.DataPropertyName = "SoQuyetDinh";
            colSoQuyetDinh.HeaderText = "Số quyết định";
            colSoQuyetDinh.MinimumWidth = 6;
            colSoQuyetDinh.Name = "colSoQuyetDinh";
            colSoQuyetDinh.ReadOnly = true;
            colSoQuyetDinh.Visible = false;
            // 
            // colTongGioKhoaHoc
            // 
            colTongGioKhoaHoc.DataPropertyName = "TongGioKhoaHoc";
            colTongGioKhoaHoc.HeaderText = "Tổng giờ khoa học";
            colTongGioKhoaHoc.MinimumWidth = 6;
            colTongGioKhoaHoc.Name = "colTongGioKhoaHoc";
            colTongGioKhoaHoc.ReadOnly = true;
            colTongGioKhoaHoc.Visible = false;
            // 
            // DeTaiNCKH
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1281, 822);
            Controls.Add(panel1);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DeTaiNCKH";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DeTaiNCKH";
            WindowState = FormWindowState.Maximized;
            Load += DeTaiNCKH_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            panel1.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiGian).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            pnlForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDeTai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Panel panel1;
        private Panel pnlInfo;
        private Panel pnlForm;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtMaDT;
        private Label label2;
        private NumericUpDown numNam;
        private NumericUpDown numThang;
        private ComboBox cbChuNhiem;
        private TextBox txtDonVi;
        private TextBox txtTenDeTai;
        private TextBox txtTongGio;
        private TextBox txtSoQD;
        private NumericUpDown numThoiGian;
        private ComboBox cbCapNhiemVu;
        private DataGridView dgvDeTai;
        private Button btnXoa;
        private Button btnThem;
        private Button btnHuy;
        private DataGridViewTextBoxColumn colMaDT;
        private DataGridViewTextBoxColumn colTenDT;
        private DataGridViewTextBoxColumn colDonViChuTri;
        private DataGridViewTextBoxColumn colChuNhiemDT;
        private DataGridViewTextBoxColumn colThangDangKi;
        private DataGridViewTextBoxColumn colNamDangKi;
        private DataGridViewTextBoxColumn colCapNhiemVu;
        private DataGridViewTextBoxColumn colThoiGianThucHien;
        private DataGridViewTextBoxColumn colSoQuyetDinh;
        private DataGridViewTextBoxColumn colTongGioKhoaHoc;
        private Button btnCapNhat;
    }
}