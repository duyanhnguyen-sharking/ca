namespace LoginRegisterWinform
{
    partial class FrmThanhVienHoiDong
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
            lblTitle = new Label();
            dgvThanhVien = new DataGridView();
            colMaCB = new DataGridViewTextBoxColumn();
            colMaHD = new DataGridViewTextBoxColumn();
            colChucDanh = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            pnlForm = new Panel();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cbChucdanh = new ComboBox();
            cbMaCB = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvThanhVien).BeginInit();
            panel1.SuspendLayout();
            pnlForm.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ControlText;
            lblTitle.Location = new Point(345, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(332, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÀNH VIÊN HỘI ĐỒNG";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // dgvThanhVien
            // 
            dgvThanhVien.AllowUserToAddRows = false;
            dgvThanhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThanhVien.BackgroundColor = Color.White;
            dgvThanhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThanhVien.Columns.AddRange(new DataGridViewColumn[] { colMaCB, colMaHD, colChucDanh });
            dgvThanhVien.Dock = DockStyle.Left;
            dgvThanhVien.Location = new Point(0, 87);
            dgvThanhVien.Name = "dgvThanhVien";
            dgvThanhVien.ReadOnly = true;
            dgvThanhVien.RowHeadersVisible = false;
            dgvThanhVien.RowHeadersWidth = 51;
            dgvThanhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThanhVien.Size = new Size(480, 520);
            dgvThanhVien.TabIndex = 1;
            // 
            // colMaCB
            // 
            colMaCB.DataPropertyName = "MaCB";
            colMaCB.HeaderText = "Mã cán bộ";
            colMaCB.MinimumWidth = 6;
            colMaCB.Name = "colMaCB";
            colMaCB.ReadOnly = true;
            // 
            // colMaHD
            // 
            colMaHD.DataPropertyName = "MaHoiDong";
            colMaHD.HeaderText = "Mã hội đồng";
            colMaHD.MinimumWidth = 6;
            colMaHD.Name = "colMaHD";
            colMaHD.ReadOnly = true;
            // 
            // colChucDanh
            // 
            colChucDanh.DataPropertyName = "ChucDanhHoiDong";
            colChucDanh.HeaderText = "Chức danh HĐ";
            colChucDanh.MinimumWidth = 6;
            colChucDanh.Name = "colChucDanh";
            colChucDanh.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(965, 87);
            panel1.TabIndex = 2;
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.FromArgb(249, 250, 251);
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(btnSua);
            pnlForm.Controls.Add(btnThem);
            pnlForm.Controls.Add(cbChucdanh);
            pnlForm.Controls.Add(cbMaCB);
            pnlForm.Controls.Add(label2);
            pnlForm.Controls.Add(label1);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(480, 87);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(485, 520);
            pnlForm.TabIndex = 3;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.Control;
            btnXoa.Location = new Point(302, 353);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(131, 45);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "🗑️ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(245, 158, 11);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Location = new Point(156, 353);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(131, 45);
            btnSua.TabIndex = 5;
            btnSua.Text = "✏️ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ButtonHighlight;
            btnThem.Location = new Point(6, 353);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(131, 45);
            btnThem.TabIndex = 4;
            btnThem.Text = "➕ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // cbChucdanh
            // 
            cbChucdanh.FormattingEnabled = true;
            cbChucdanh.Items.AddRange(new object[] { "Chủ tịch", "Phản biện", "Ủy viên", "Thư ký" });
            cbChucdanh.Location = new Point(33, 212);
            cbChucdanh.Name = "cbChucdanh";
            cbChucdanh.Size = new Size(270, 28);
            cbChucdanh.TabIndex = 3;
            // 
            // cbMaCB
            // 
            cbMaCB.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaCB.FormattingEnabled = true;
            cbMaCB.Location = new Point(33, 59);
            cbMaCB.Name = "cbMaCB";
            cbMaCB.Size = new Size(270, 28);
            cbMaCB.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(33, 171);
            label2.Name = "label2";
            label2.Size = new Size(184, 25);
            label2.TabIndex = 1;
            label2.Text = "Chức danh hội đồng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(33, 17);
            label1.Name = "label1";
            label1.Size = new Size(101, 25);
            label1.TabIndex = 0;
            label1.Text = "Mã cán bộ";
            // 
            // FrmThanhVienHoiDong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(965, 607);
            Controls.Add(pnlForm);
            Controls.Add(dgvThanhVien);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmThanhVienHoiDong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmThanhVienHoiDong";
            WindowState = FormWindowState.Maximized;
            Load += FrmThanhVienHoiDong_Load;
            ((System.ComponentModel.ISupportInitialize)dgvThanhVien).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private DataGridView dgvThanhVien;
        private Panel panel1;
        private Panel pnlForm;
        private ComboBox cbChucdanh;
        private ComboBox cbMaCB;
        private Label label2;
        private Label label1;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridViewTextBoxColumn colMaCB;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colChucDanh;
    }
}