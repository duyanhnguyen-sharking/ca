namespace LoginRegisterWinform
{
    partial class FrmKeHoachNCKH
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
            cboDeTai = new ComboBox();
            txtNoiDung = new TextBox();
            dtBatDau = new DateTimePicker();
            btnThem = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtKetQua = new TextBox();
            dtKetThuc = new DateTimePicker();
            label6 = new Label();
            btnCapNhat = new Button();
            btnHoanThanh = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            panel4 = new Panel();
            panel6 = new Panel();
            panel3 = new Panel();
            dgvNhiemVu = new DataGridView();
            colMaNhiemVu = new DataGridViewTextBoxColumn();
            colMaDT = new DataGridViewTextBoxColumn();
            colNoiDung = new DataGridViewTextBoxColumn();
            colKetQuaCanDat = new DataGridViewTextBoxColumn();
            colThoiGianBatDau = new DataGridViewTextBoxColumn();
            colThoiHan = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            panel5 = new Panel();
            btnHuy = new Button();
            btnXem = new Button();
            btnXoa = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel6.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).BeginInit();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // cboDeTai
            // 
            cboDeTai.Font = new Font("Segoe UI", 16.2F);
            cboDeTai.FormattingEnabled = true;
            cboDeTai.Location = new Point(215, 36);
            cboDeTai.Margin = new Padding(3, 4, 3, 4);
            cboDeTai.Name = "cboDeTai";
            cboDeTai.Size = new Size(502, 45);
            cboDeTai.TabIndex = 0;
            cboDeTai.SelectedIndexChanged += cboDeTai_SelectedIndexChanged;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Cursor = Cursors.IBeam;
            txtNoiDung.Font = new Font("Segoe UI", 16.2F);
            txtNoiDung.Location = new Point(215, 101);
            txtNoiDung.Margin = new Padding(3, 4, 3, 4);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(502, 43);
            txtNoiDung.TabIndex = 1;
            // 
            // dtBatDau
            // 
            dtBatDau.Font = new Font("Segoe UI", 16.2F);
            dtBatDau.Location = new Point(215, 232);
            dtBatDau.Margin = new Padding(3, 4, 3, 4);
            dtBatDau.Name = "dtBatDau";
            dtBatDau.Size = new Size(331, 43);
            dtBatDau.TabIndex = 2;
            // 
            // btnThem
            // 
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnThem.Location = new Point(819, 36);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(184, 50);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(19, 34);
            label1.Name = "label1";
            label1.Size = new Size(129, 47);
            label1.TabIndex = 5;
            label1.Text = "Đề Tài";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label2.Location = new Point(19, 98);
            label2.Name = "label2";
            label2.Size = new Size(164, 47);
            label2.TabIndex = 6;
            label2.Text = "Nội Dung Nhiệm Vụ";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label3.Location = new Point(19, 158);
            label3.Name = "label3";
            label3.Size = new Size(164, 47);
            label3.TabIndex = 7;
            label3.Text = "Kết Quả Cần Đạt";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label4.Location = new Point(19, 230);
            label4.Name = "label4";
            label4.Size = new Size(164, 47);
            label4.TabIndex = 8;
            label4.Text = "Thời Gian Bắt Đầu";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label5.Location = new Point(19, 302);
            label5.Name = "label5";
            label5.Size = new Size(164, 47);
            label5.TabIndex = 9;
            label5.Text = "Thời Hạn Hoàn Thành";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtKetQua
            // 
            txtKetQua.Cursor = Cursors.IBeam;
            txtKetQua.Font = new Font("Segoe UI", 16.2F);
            txtKetQua.Location = new Point(215, 160);
            txtKetQua.Margin = new Padding(3, 4, 3, 4);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(502, 43);
            txtKetQua.TabIndex = 10;
            // 
            // dtKetThuc
            // 
            dtKetThuc.Font = new Font("Segoe UI", 16.2F);
            dtKetThuc.Location = new Point(215, 302);
            dtKetThuc.Margin = new Padding(3, 4, 3, 4);
            dtKetThuc.Name = "dtKetThuc";
            dtKetThuc.Size = new Size(331, 43);
            dtKetThuc.TabIndex = 11;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(204, 12);
            label6.Name = "label6";
            label6.Size = new Size(739, 49);
            label6.TabIndex = 12;
            label6.Text = "NHIỆM VỤ NGHIÊN CỨU KHOA HỌC";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Cursor = Cursors.Hand;
            btnCapNhat.FlatStyle = FlatStyle.Popup;
            btnCapNhat.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnCapNhat.Location = new Point(819, 112);
            btnCapNhat.Margin = new Padding(3, 4, 3, 4);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(184, 50);
            btnCapNhat.TabIndex = 13;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnHoanThanh
            // 
            btnHoanThanh.BackColor = SystemColors.GradientActiveCaption;
            btnHoanThanh.Cursor = Cursors.Hand;
            btnHoanThanh.FlatStyle = FlatStyle.Popup;
            btnHoanThanh.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnHoanThanh.Location = new Point(1017, 189);
            btnHoanThanh.Margin = new Padding(3, 4, 3, 4);
            btnHoanThanh.Name = "btnHoanThanh";
            btnHoanThanh.Size = new Size(223, 50);
            btnHoanThanh.TabIndex = 14;
            btnHoanThanh.Text = "Hoàn thành";
            btnHoanThanh.UseVisualStyleBackColor = false;
            btnHoanThanh.Click += btnHoanThanh_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 94, 32);
            panel1.Controls.Add(label6);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(10, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(1243, 64);
            panel1.TabIndex = 15;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1263, 1153);
            panel2.TabIndex = 16;
            // 
            // panel4
            // 
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel1);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(10);
            panel4.Size = new Size(1263, 1153);
            panel4.TabIndex = 6;
            // 
            // panel6
            // 
            panel6.Controls.Add(panel3);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(10, 74);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(10);
            panel6.Size = new Size(1243, 602);
            panel6.TabIndex = 17;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvNhiemVu);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(10, 10);
            panel3.Name = "panel3";
            panel3.Size = new Size(1223, 582);
            panel3.TabIndex = 5;
            // 
            // dgvNhiemVu
            // 
            dgvNhiemVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhiemVu.BackgroundColor = Color.White;
            dgvNhiemVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhiemVu.Columns.AddRange(new DataGridViewColumn[] { colMaNhiemVu, colMaDT, colNoiDung, colKetQuaCanDat, colThoiGianBatDau, colThoiHan, colTrangThai });
            dgvNhiemVu.Dock = DockStyle.Fill;
            dgvNhiemVu.Location = new Point(0, 0);
            dgvNhiemVu.Name = "dgvNhiemVu";
            dgvNhiemVu.RowHeadersWidth = 51;
            dgvNhiemVu.Size = new Size(1223, 582);
            dgvNhiemVu.TabIndex = 0;
            dgvNhiemVu.CellClick += dgvNhiemVu_CellClick;
            // 
            // colMaNhiemVu
            // 
            colMaNhiemVu.DataPropertyName = "MaNhiemVu";
            colMaNhiemVu.HeaderText = "MaNhiemVu";
            colMaNhiemVu.MinimumWidth = 6;
            colMaNhiemVu.Name = "colMaNhiemVu";
            colMaNhiemVu.ReadOnly = true;
            colMaNhiemVu.Visible = false;
            // 
            // colMaDT
            // 
            colMaDT.DataPropertyName = "MaDT";
            colMaDT.HeaderText = "Mã";
            colMaDT.MinimumWidth = 6;
            colMaDT.Name = "colMaDT";
            // 
            // colNoiDung
            // 
            colNoiDung.DataPropertyName = "NoiDung";
            colNoiDung.HeaderText = "Nội dung";
            colNoiDung.MinimumWidth = 6;
            colNoiDung.Name = "colNoiDung";
            colNoiDung.ReadOnly = true;
            // 
            // colKetQuaCanDat
            // 
            colKetQuaCanDat.DataPropertyName = "KetQuaCanDat";
            colKetQuaCanDat.HeaderText = "Kết quả";
            colKetQuaCanDat.MinimumWidth = 6;
            colKetQuaCanDat.Name = "colKetQuaCanDat";
            colKetQuaCanDat.ReadOnly = true;
            // 
            // colThoiGianBatDau
            // 
            colThoiGianBatDau.DataPropertyName = "ThoiGianBatDau";
            colThoiGianBatDau.HeaderText = "Thời gian";
            colThoiGianBatDau.MinimumWidth = 6;
            colThoiGianBatDau.Name = "colThoiGianBatDau";
            colThoiGianBatDau.ReadOnly = true;
            // 
            // colThoiHan
            // 
            colThoiHan.DataPropertyName = "ThoiHanHoanThanh";
            colThoiHan.HeaderText = "Thời hạn";
            colThoiHan.MinimumWidth = 6;
            colThoiHan.Name = "colThoiHan";
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnHuy);
            panel5.Controls.Add(btnXem);
            panel5.Controls.Add(dtKetThuc);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(btnXoa);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(label1);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(txtKetQua);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(btnHoanThanh);
            panel5.Controls.Add(btnThem);
            panel5.Controls.Add(cboDeTai);
            panel5.Controls.Add(dtBatDau);
            panel5.Controls.Add(btnCapNhat);
            panel5.Controls.Add(txtNoiDung);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(10, 676);
            panel5.Name = "panel5";
            panel5.Size = new Size(1243, 467);
            panel5.TabIndex = 16;
            // 
            // btnHuy
            // 
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatStyle = FlatStyle.Popup;
            btnHuy.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnHuy.Location = new Point(1029, 112);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(184, 50);
            btnHuy.TabIndex = 17;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXem
            // 
            btnXem.Cursor = Cursors.Hand;
            btnXem.FlatStyle = FlatStyle.Popup;
            btnXem.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnXem.Location = new Point(1029, 36);
            btnXem.Margin = new Padding(3, 4, 3, 4);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(184, 50);
            btnXem.TabIndex = 16;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnXoa.Location = new Point(819, 189);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(184, 50);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // FrmKeHoachNCKH
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1263, 1153);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmKeHoachNCKH";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmKeHoachNCKH";
            WindowState = FormWindowState.Maximized;
            Load += FrmKeHoachNCKH_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboDeTai;
        private TextBox txtNoiDung;
        private DateTimePicker dtBatDau;
        private Button btnThem;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtKetQua;
        private DateTimePicker dtKetThuc;
        private Label label6;
        private Button btnCapNhat;
        private Button btnHoanThanh;
        private Panel panel1;
        private Panel panel2;
        private Panel panel4;
        private Button btnXoa;
        private Panel panel3;
        private Panel panel5;
        private Panel panel6;
        private DataGridView dgvNhiemVu;
        private Button btnXem;
        private Button btnHuy;
        private DataGridViewTextBoxColumn colMaNhiemVu;
        private DataGridViewTextBoxColumn colMaDT;
        private DataGridViewTextBoxColumn colNoiDung;
        private DataGridViewTextBoxColumn colKetQuaCanDat;
        private DataGridViewTextBoxColumn colThoiGianBatDau;
        private DataGridViewTextBoxColumn colThoiHan;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}