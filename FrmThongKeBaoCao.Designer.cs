namespace LoginRegisterWinform
{
    partial class FrmThongKeBaoCao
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
            panel1 = new Panel();
            label1 = new Label();
            pnlStats = new Panel();
            cardNam = new Panel();
            cbNam = new ComboBox();
            lblNam = new Label();
            cardTongGio = new Panel();
            lblTongGio = new Label();
            label4 = new Label();
            cardTongDeTai = new Panel();
            lblTongDeTai = new Label();
            label2 = new Label();
            cardChuNhiem = new Panel();
            lblChuNhiem = new Label();
            lblChuNhiem1 = new Label();
            pnlGrid = new Panel();
            dgvThongKe = new DataGridView();
            colMaDT = new DataGridViewTextBoxColumn();
            colTenDT = new DataGridViewTextBoxColumn();
            colDonVi = new DataGridViewTextBoxColumn();
            colChuNhiemDT = new DataGridViewTextBoxColumn();
            colNam = new DataGridViewTextBoxColumn();
            colCapNhiemVu = new DataGridViewTextBoxColumn();
            colThoiGianThucHien = new DataGridViewTextBoxColumn();
            colTongGioKhoaHoc = new DataGridViewTextBoxColumn();
            pnlAction = new Panel();
            btnXuat = new Button();
            btnLamMoi = new Button();
            panel1.SuspendLayout();
            pnlStats.SuspendLayout();
            cardNam.SuspendLayout();
            cardTongGio.SuspendLayout();
            cardTongDeTai.SuspendLayout();
            cardChuNhiem.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            pnlAction.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 94, 32);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1281, 125);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(432, 39);
            label1.Name = "label1";
            label1.Size = new Size(527, 50);
            label1.TabIndex = 0;
            label1.Text = "THỐNG KÊ – BÁO CÁO NCKH";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStats
            // 
            pnlStats.AutoSize = true;
            pnlStats.Controls.Add(cardNam);
            pnlStats.Controls.Add(cardTongGio);
            pnlStats.Controls.Add(cardTongDeTai);
            pnlStats.Controls.Add(cardChuNhiem);
            pnlStats.Location = new Point(12, 131);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(20);
            pnlStats.Size = new Size(1257, 322);
            pnlStats.TabIndex = 1;
            // 
            // cardNam
            // 
            cardNam.BorderStyle = BorderStyle.FixedSingle;
            cardNam.Controls.Add(cbNam);
            cardNam.Controls.Add(lblNam);
            cardNam.Dock = DockStyle.Left;
            cardNam.Location = new Point(932, 20);
            cardNam.Name = "cardNam";
            cardNam.Size = new Size(304, 282);
            cardNam.TabIndex = 2;
            // 
            // cbNam
            // 
            cbNam.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNam.FormattingEnabled = true;
            cbNam.Location = new Point(119, 84);
            cbNam.Name = "cbNam";
            cbNam.Size = new Size(120, 28);
            cbNam.TabIndex = 2;
            cbNam.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblNam
            // 
            lblNam.AutoSize = true;
            lblNam.ForeColor = Color.Gray;
            lblNam.Location = new Point(3, 88);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(110, 20);
            lblNam.TabIndex = 1;
            lblNam.Text = "NĂM ĐĂNG KÝ";
            // 
            // cardTongGio
            // 
            cardTongGio.BorderStyle = BorderStyle.FixedSingle;
            cardTongGio.Controls.Add(lblTongGio);
            cardTongGio.Controls.Add(label4);
            cardTongGio.Dock = DockStyle.Left;
            cardTongGio.Location = new Point(628, 20);
            cardTongGio.Margin = new Padding(10);
            cardTongGio.Name = "cardTongGio";
            cardTongGio.Size = new Size(304, 282);
            cardTongGio.TabIndex = 1;
            // 
            // lblTongGio
            // 
            lblTongGio.AutoSize = true;
            lblTongGio.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongGio.ForeColor = Color.FromArgb(30, 136, 229);
            lblTongGio.Location = new Point(157, 73);
            lblTongGio.Name = "lblTongGio";
            lblTongGio.Size = new Size(33, 38);
            lblTongGio.TabIndex = 1;
            lblTongGio.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Gray;
            label4.Location = new Point(15, 87);
            label4.Name = "label4";
            label4.Size = new Size(122, 20);
            label4.TabIndex = 0;
            label4.Text = "TỔNG GIỜ NCKH";
            // 
            // cardTongDeTai
            // 
            cardTongDeTai.BorderStyle = BorderStyle.FixedSingle;
            cardTongDeTai.Controls.Add(lblTongDeTai);
            cardTongDeTai.Controls.Add(label2);
            cardTongDeTai.Dock = DockStyle.Left;
            cardTongDeTai.Location = new Point(324, 20);
            cardTongDeTai.Margin = new Padding(10);
            cardTongDeTai.Name = "cardTongDeTai";
            cardTongDeTai.Size = new Size(304, 282);
            cardTongDeTai.TabIndex = 0;
            // 
            // lblTongDeTai
            // 
            lblTongDeTai.AutoSize = true;
            lblTongDeTai.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongDeTai.ForeColor = Color.FromArgb(30, 136, 229);
            lblTongDeTai.Location = new Point(127, 73);
            lblTongDeTai.Name = "lblTongDeTai";
            lblTongDeTai.Size = new Size(33, 38);
            lblTongDeTai.TabIndex = 1;
            lblTongDeTai.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(15, 87);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 0;
            label2.Text = "Tổng đề tài";
            // 
            // cardChuNhiem
            // 
            cardChuNhiem.BorderStyle = BorderStyle.FixedSingle;
            cardChuNhiem.Controls.Add(lblChuNhiem);
            cardChuNhiem.Controls.Add(lblChuNhiem1);
            cardChuNhiem.Dock = DockStyle.Left;
            cardChuNhiem.Location = new Point(20, 20);
            cardChuNhiem.Margin = new Padding(10);
            cardChuNhiem.Name = "cardChuNhiem";
            cardChuNhiem.Size = new Size(304, 282);
            cardChuNhiem.TabIndex = 3;
            // 
            // lblChuNhiem
            // 
            lblChuNhiem.AutoSize = true;
            lblChuNhiem.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChuNhiem.ForeColor = Color.FromArgb(245, 124, 0);
            lblChuNhiem.Location = new Point(157, 73);
            lblChuNhiem.Name = "lblChuNhiem";
            lblChuNhiem.Size = new Size(33, 38);
            lblChuNhiem.TabIndex = 1;
            lblChuNhiem.Text = "0";
            // 
            // lblChuNhiem1
            // 
            lblChuNhiem1.AutoSize = true;
            lblChuNhiem1.ForeColor = Color.Gray;
            lblChuNhiem1.Location = new Point(15, 87);
            lblChuNhiem1.Name = "lblChuNhiem1";
            lblChuNhiem1.Size = new Size(90, 20);
            lblChuNhiem1.TabIndex = 0;
            lblChuNhiem1.Text = "CHỦ NHIỆM";
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvThongKe);
            pnlGrid.Location = new Point(12, 474);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(10);
            pnlGrid.Size = new Size(1257, 667);
            pnlGrid.TabIndex = 2;
            // 
            // dgvThongKe
            // 
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.BackgroundColor = Color.White;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThongKe.Columns.AddRange(new DataGridViewColumn[] { colMaDT, colTenDT, colDonVi, colChuNhiemDT, colNam, colCapNhiemVu, colThoiGianThucHien, colTongGioKhoaHoc });
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.Location = new Point(10, 10);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(1237, 647);
            dgvThongKe.TabIndex = 0;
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
            // colDonVi
            // 
            colDonVi.DataPropertyName = "DonViChuTri";
            colDonVi.HeaderText = "Đơn vị chủ trì";
            colDonVi.MinimumWidth = 6;
            colDonVi.Name = "colDonVi";
            colDonVi.ReadOnly = true;
            // 
            // colChuNhiemDT
            // 
            colChuNhiemDT.DataPropertyName = "ChuNhiemDT";
            colChuNhiemDT.HeaderText = "Chủ nhiệm";
            colChuNhiemDT.MinimumWidth = 6;
            colChuNhiemDT.Name = "colChuNhiemDT";
            colChuNhiemDT.ReadOnly = true;
            // 
            // colNam
            // 
            colNam.DataPropertyName = "NamDangKy";
            colNam.HeaderText = "Năm đăng ký";
            colNam.MinimumWidth = 6;
            colNam.Name = "colNam";
            colNam.ReadOnly = true;
            // 
            // colCapNhiemVu
            // 
            colCapNhiemVu.DataPropertyName = "CapNhiemVu";
            colCapNhiemVu.HeaderText = "Cấp nhiệm vụ";
            colCapNhiemVu.MinimumWidth = 6;
            colCapNhiemVu.Name = "colCapNhiemVu";
            colCapNhiemVu.ReadOnly = true;
            // 
            // colThoiGianThucHien
            // 
            colThoiGianThucHien.DataPropertyName = "ThoiGianThucHien";
            colThoiGianThucHien.HeaderText = "Thời gian thực hiện";
            colThoiGianThucHien.MinimumWidth = 6;
            colThoiGianThucHien.Name = "colThoiGianThucHien";
            colThoiGianThucHien.ReadOnly = true;
            // 
            // colTongGioKhoaHoc
            // 
            colTongGioKhoaHoc.DataPropertyName = "TongGioKhoaHoc";
            colTongGioKhoaHoc.HeaderText = "Tổng giờ khoa học";
            colTongGioKhoaHoc.MinimumWidth = 6;
            colTongGioKhoaHoc.Name = "colTongGioKhoaHoc";
            colTongGioKhoaHoc.ReadOnly = true;
            // 
            // pnlAction
            // 
            pnlAction.AutoSize = true;
            pnlAction.BackColor = Color.WhiteSmoke;
            pnlAction.Controls.Add(btnXuat);
            pnlAction.Controls.Add(btnLamMoi);
            pnlAction.Dock = DockStyle.Bottom;
            pnlAction.Location = new Point(0, 1161);
            pnlAction.Name = "pnlAction";
            pnlAction.Size = new Size(1281, 39);
            pnlAction.TabIndex = 3;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(656, 7);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(115, 29);
            btnXuat.TabIndex = 1;
            btnXuat.Text = "Xuất báo cáo";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(373, 7);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 0;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // FrmThongKeBaoCao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1281, 1200);
            Controls.Add(pnlGrid);
            Controls.Add(pnlAction);
            Controls.Add(pnlStats);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmThongKeBaoCao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmThongKeBaoCao";
            WindowState = FormWindowState.Maximized;
            Load += FrmThongKeBaoCao_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlStats.ResumeLayout(false);
            cardNam.ResumeLayout(false);
            cardNam.PerformLayout();
            cardTongGio.ResumeLayout(false);
            cardTongGio.PerformLayout();
            cardTongDeTai.ResumeLayout(false);
            cardTongDeTai.PerformLayout();
            cardChuNhiem.ResumeLayout(false);
            cardChuNhiem.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            pnlAction.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel pnlStats;
        private Panel cardTongDeTai;
        private Label lblTongDeTai;
        private Label label2;
        private Panel cardTongGio;
        private Label lblTongGio;
        private Label label4;
        private Panel cardChuNhiem;
        private Label lblChuNhiem;
        private Label lblChuNhiem1;
        private Panel cardNam;
        private ComboBox cbNam;
        private Label lblNam;
        private Panel pnlGrid;
        private DataGridView dgvThongKe;
        private Panel pnlAction;
        private Button btnXuat;
        private Button btnLamMoi;
        private DataGridViewTextBoxColumn colMaDT;
        private DataGridViewTextBoxColumn colTenDT;
        private DataGridViewTextBoxColumn colDonVi;
        private DataGridViewTextBoxColumn colChuNhiemDT;
        private DataGridViewTextBoxColumn colNam;
        private DataGridViewTextBoxColumn colCapNhiemVu;
        private DataGridViewTextBoxColumn colThoiGianThucHien;
        private DataGridViewTextBoxColumn colTongGioKhoaHoc;
    }
}