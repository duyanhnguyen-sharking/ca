namespace LoginRegisterWinform
{
    partial class FrmDanhSachHoiDongCon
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
        /// Required method for Designer support - do not modifydgvHoiDong
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            colMaHD = new DataGridViewTextBoxColumn();
            colMaDeTai = new DataGridViewTextBoxColumn();
            colTenNhiemVu = new DataGridViewTextBoxColumn();
            btnSua = new Button();
            btnXoa = new Button();
            dgvHoiDong = new DataGridView();
            colMaHoiDong = new DataGridViewTextBoxColumn();
            colMaDT = new DataGridViewComboBoxColumn();
            colTenNV = new DataGridViewTextBoxColumn();
            colNgayDG = new DataGridViewTextBoxColumn();
            btnLuu = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvHoiDong).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(229, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(476, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "DANH SÁCH HỘI ĐỒNG";
            // 
            // colMaHD
            // 
            colMaHD.HeaderText = "Mã hội đồng";
            colMaHD.MinimumWidth = 6;
            colMaHD.Name = "colMaHD";
            colMaHD.ReadOnly = true;
            colMaHD.Width = 125;
            // 
            // colMaDeTai
            // 
            colMaDeTai.HeaderText = "Mã đề tài";
            colMaDeTai.MinimumWidth = 6;
            colMaDeTai.Name = "colMaDeTai";
            colMaDeTai.ReadOnly = true;
            colMaDeTai.Width = 125;
            // 
            // colTenNhiemVu
            // 
            colTenNhiemVu.HeaderText = "Tên nhiệm vụ";
            colTenNhiemVu.MinimumWidth = 6;
            colTenNhiemVu.Name = "colTenNhiemVu";
            colTenNhiemVu.ReadOnly = true;
            colTenNhiemVu.Width = 125;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Gray;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(405, 40);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(114, 48);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightSeaGreen;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(551, 40);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(114, 48);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvHoiDong
            // 
            dgvHoiDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoiDong.BackgroundColor = Color.White;
            dgvHoiDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoiDong.Columns.AddRange(new DataGridViewColumn[] { colMaHoiDong, colMaDT, colTenNV, colNgayDG });
            dgvHoiDong.Dock = DockStyle.Fill;
            dgvHoiDong.Location = new Point(0, 0);
            dgvHoiDong.Name = "dgvHoiDong";
            dgvHoiDong.RowHeadersVisible = false;
            dgvHoiDong.RowHeadersWidth = 51;
            dgvHoiDong.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvHoiDong.Size = new Size(945, 795);
            dgvHoiDong.TabIndex = 5;
            dgvHoiDong.DataError += dgvHoiDong_DataError;
            dgvHoiDong.SelectionChanged += dgvHoiDong_SelectionChanged;
            dgvHoiDong.KeyDown += dgvHoiDong_KeyDown;
            // 
            // colMaHoiDong
            // 
            colMaHoiDong.DataPropertyName = "MaHoiDong";
            colMaHoiDong.HeaderText = "Mã hội đồng";
            colMaHoiDong.MinimumWidth = 6;
            colMaHoiDong.Name = "colMaHoiDong";
            // 
            // colMaDT
            // 
            colMaDT.DataPropertyName = "MaDT";
            colMaDT.HeaderText = "Mã đề tài";
            colMaDT.MinimumWidth = 6;
            colMaDT.Name = "colMaDT";
            // 
            // colTenNV
            // 
            colTenNV.DataPropertyName = "TenNhiemVu";
            colTenNV.HeaderText = "Tên nhiệm vụ";
            colTenNV.MinimumWidth = 6;
            colTenNV.Name = "colTenNV";
            // 
            // colNgayDG
            // 
            colNgayDG.DataPropertyName = "NgayDanhGia";
            colNgayDG.HeaderText = "Ngày đánh giá";
            colNgayDG.MinimumWidth = 6;
            colNgayDG.Name = "colNgayDG";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.Olive;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(255, 40);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(114, 48);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(10, 10);
            panel1.Name = "panel1";
            panel1.Size = new Size(945, 125);
            panel1.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnXoa);
            panel2.Controls.Add(btnLuu);
            panel2.Controls.Add(btnSua);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(10, 930);
            panel2.Name = "panel2";
            panel2.Size = new Size(945, 125);
            panel2.TabIndex = 8;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvHoiDong);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(10, 135);
            panel3.Name = "panel3";
            panel3.Size = new Size(945, 795);
            panel3.TabIndex = 9;
            // 
            // FrmDanhSachHoiDongCon
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(965, 1065);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmDanhSachHoiDongCon";
            Padding = new Padding(10);
            Text = "FrmDanhSachHoiDongCon";
            Load += FrmDanhSachHoiDongCon_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoiDong).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colMaDeTai;
        private DataGridViewTextBoxColumn colTenNhiemVu;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvHoiDong;
        private DataGridViewTextBoxColumn colMaHoiDong;
        private DataGridViewComboBoxColumn colMaDT;
        private DataGridViewTextBoxColumn colTenNV;
        private DataGridViewTextBoxColumn colNgayDG;
        private Button btnLuu;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
    }
}