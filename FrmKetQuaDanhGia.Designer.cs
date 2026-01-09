namespace LoginRegisterWinform
{
    partial class FrmKetQuaDanhGia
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlRoot = new Panel();
            pnlFooter = new Panel();
            lblKetLuan = new Label();
            lblTongPhieu = new Label();
            lblThongQua = new Label();
            pnlMain = new Panel();
            groupBox1 = new GroupBox();
            btnLuuDanhGia = new Button();
            rdoKhongThongQua = new RadioButton();
            rdoThongQua = new RadioButton();
            dgvKetQuaDanhGia = new DataGridView();
            colMaHoiDong = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colMaCB = new DataGridViewTextBoxColumn();
            colTongPhieu = new DataGridViewTextBoxColumn();
            colChucDanhHoiDong = new DataGridViewTextBoxColumn();
            colKetQua = new DataGridViewTextBoxColumn();
            pnlFilter = new Panel();
            txtNhiemVu = new TextBox();
            labelNhiemvu = new Label();
            txtDeTai = new TextBox();
            label2 = new Label();
            btnXemKetQua = new Button();
            cboHoiDong = new ComboBox();
            lblHoiDong = new Label();
            pnlHeader = new Panel();
            label1 = new Label();
            lblTitle = new Label();
            pnlRoot.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlMain.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQuaDanhGia).BeginInit();
            pnlFilter.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRoot
            // 
            pnlRoot.BackColor = Color.FromArgb(245, 246, 250);
            pnlRoot.Controls.Add(pnlFooter);
            pnlRoot.Controls.Add(pnlMain);
            pnlRoot.Controls.Add(pnlFilter);
            pnlRoot.Controls.Add(pnlHeader);
            pnlRoot.Dock = DockStyle.Fill;
            pnlRoot.Location = new Point(0, 0);
            pnlRoot.Name = "pnlRoot";
            pnlRoot.Size = new Size(996, 779);
            pnlRoot.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(lblKetLuan);
            pnlFooter.Controls.Add(lblTongPhieu);
            pnlFooter.Controls.Add(lblThongQua);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 654);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(996, 125);
            pnlFooter.TabIndex = 3;
            // 
            // lblKetLuan
            // 
            lblKetLuan.AutoSize = true;
            lblKetLuan.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKetLuan.ForeColor = Color.Red;
            lblKetLuan.Location = new Point(72, 69);
            lblKetLuan.Name = "lblKetLuan";
            lblKetLuan.Size = new Size(59, 25);
            lblKetLuan.TabIndex = 3;
            lblKetLuan.Text = "label3";
            // 
            // lblTongPhieu
            // 
            lblTongPhieu.AutoSize = true;
            lblTongPhieu.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongPhieu.Location = new Point(321, 26);
            lblTongPhieu.Name = "lblTongPhieu";
            lblTongPhieu.Size = new Size(120, 23);
            lblTongPhieu.TabIndex = 2;
            lblTongPhieu.Text = "Tổng phiếu : 0";
            // 
            // lblThongQua
            // 
            lblThongQua.AutoSize = true;
            lblThongQua.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblThongQua.Location = new Point(72, 26);
            lblThongQua.Name = "lblThongQua";
            lblThongQua.Size = new Size(116, 23);
            lblThongQua.TabIndex = 0;
            lblThongQua.Text = "Thông qua : 0";
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(groupBox1);
            pnlMain.Controls.Add(dgvKetQuaDanhGia);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 309);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(10);
            pnlMain.Size = new Size(996, 470);
            pnlMain.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLuuDanhGia);
            groupBox1.Controls.Add(rdoKhongThongQua);
            groupBox1.Controls.Add(rdoThongQua);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(3, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(990, 106);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kết quả đánh giá";
            // 
            // btnLuuDanhGia
            // 
            btnLuuDanhGia.BackColor = Color.Green;
            btnLuuDanhGia.FlatStyle = FlatStyle.Flat;
            btnLuuDanhGia.ForeColor = Color.White;
            btnLuuDanhGia.Location = new Point(417, 57);
            btnLuuDanhGia.Name = "btnLuuDanhGia";
            btnLuuDanhGia.Size = new Size(157, 43);
            btnLuuDanhGia.TabIndex = 2;
            btnLuuDanhGia.Text = "Lưu đánh giá";
            btnLuuDanhGia.UseVisualStyleBackColor = false;
            btnLuuDanhGia.Click += btnLuuDanhGia_Click;
            // 
            // rdoKhongThongQua
            // 
            rdoKhongThongQua.Location = new Point(652, 26);
            rdoKhongThongQua.Name = "rdoKhongThongQua";
            rdoKhongThongQua.Size = new Size(165, 50);
            rdoKhongThongQua.TabIndex = 1;
            rdoKhongThongQua.TabStop = true;
            rdoKhongThongQua.Text = "Không thông qua";
            rdoKhongThongQua.TextAlign = ContentAlignment.MiddleCenter;
            rdoKhongThongQua.UseVisualStyleBackColor = true;
            // 
            // rdoThongQua
            // 
            rdoThongQua.Location = new Point(198, 26);
            rdoThongQua.Name = "rdoThongQua";
            rdoThongQua.Size = new Size(156, 50);
            rdoThongQua.TabIndex = 0;
            rdoThongQua.TabStop = true;
            rdoThongQua.Text = "Thông qua";
            rdoThongQua.TextAlign = ContentAlignment.MiddleCenter;
            rdoThongQua.UseVisualStyleBackColor = true;
            // 
            // dgvKetQuaDanhGia
            // 
            dgvKetQuaDanhGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQuaDanhGia.BackgroundColor = Color.White;
            dgvKetQuaDanhGia.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKetQuaDanhGia.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKetQuaDanhGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQuaDanhGia.Columns.AddRange(new DataGridViewColumn[] { colMaHoiDong, colHoTen, colMaCB, colTongPhieu, colChucDanhHoiDong, colKetQua });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvKetQuaDanhGia.DefaultCellStyle = dataGridViewCellStyle2;
            dgvKetQuaDanhGia.Location = new Point(3, 118);
            dgvKetQuaDanhGia.Name = "dgvKetQuaDanhGia";
            dgvKetQuaDanhGia.RowHeadersVisible = false;
            dgvKetQuaDanhGia.RowHeadersWidth = 51;
            dgvKetQuaDanhGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQuaDanhGia.Size = new Size(990, 365);
            dgvKetQuaDanhGia.TabIndex = 0;
            dgvKetQuaDanhGia.CellClick += dgvKetQuaDanhGia_CellClick;
            dgvKetQuaDanhGia.CellFormatting += dgvKetQuaDanhGia_CellFormatting;
            // 
            // colMaHoiDong
            // 
            colMaHoiDong.DataPropertyName = "MaHoiDong";
            colMaHoiDong.HeaderText = "Mã hội đồng";
            colMaHoiDong.MinimumWidth = 6;
            colMaHoiDong.Name = "colMaHoiDong";
            colMaHoiDong.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Người đánh giá";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colMaCB
            // 
            colMaCB.DataPropertyName = "MaCB";
            colMaCB.HeaderText = "Mã cán bộ";
            colMaCB.MinimumWidth = 6;
            colMaCB.Name = "colMaCB";
            colMaCB.ReadOnly = true;
            colMaCB.Visible = false;
            // 
            // colTongPhieu
            // 
            colTongPhieu.DataPropertyName = "TongPhieu";
            colTongPhieu.HeaderText = "Tổng phiếu";
            colTongPhieu.MinimumWidth = 6;
            colTongPhieu.Name = "colTongPhieu";
            colTongPhieu.ReadOnly = true;
            // 
            // colChucDanhHoiDong
            // 
            colChucDanhHoiDong.DataPropertyName = "ChucDanhHoiDong";
            colChucDanhHoiDong.HeaderText = "Chức danh hội đồng";
            colChucDanhHoiDong.MinimumWidth = 6;
            colChucDanhHoiDong.Name = "colChucDanhHoiDong";
            colChucDanhHoiDong.ReadOnly = true;
            // 
            // colKetQua
            // 
            colKetQua.DataPropertyName = "KetQua";
            colKetQua.HeaderText = "Kết quả";
            colKetQua.MinimumWidth = 6;
            colKetQua.Name = "colKetQua";
            colKetQua.ReadOnly = true;
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(txtNhiemVu);
            pnlFilter.Controls.Add(labelNhiemvu);
            pnlFilter.Controls.Add(txtDeTai);
            pnlFilter.Controls.Add(label2);
            pnlFilter.Controls.Add(btnXemKetQua);
            pnlFilter.Controls.Add(cboHoiDong);
            pnlFilter.Controls.Add(lblHoiDong);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 95);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(996, 214);
            pnlFilter.TabIndex = 1;
            // 
            // txtNhiemVu
            // 
            txtNhiemVu.Location = new Point(228, 141);
            txtNhiemVu.Name = "txtNhiemVu";
            txtNhiemVu.ReadOnly = true;
            txtNhiemVu.Size = new Size(250, 27);
            txtNhiemVu.TabIndex = 6;
            // 
            // labelNhiemvu
            // 
            labelNhiemvu.AutoSize = true;
            labelNhiemvu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNhiemvu.Location = new Point(97, 137);
            labelNhiemvu.Name = "labelNhiemvu";
            labelNhiemvu.Size = new Size(109, 28);
            labelNhiemvu.TabIndex = 5;
            labelNhiemvu.Text = "Nhiệm vụ:";
            // 
            // txtDeTai
            // 
            txtDeTai.Location = new Point(228, 78);
            txtDeTai.Name = "txtDeTai";
            txtDeTai.ReadOnly = true;
            txtDeTai.Size = new Size(250, 27);
            txtDeTai.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(97, 74);
            label2.Name = "label2";
            label2.Size = new Size(74, 28);
            label2.TabIndex = 3;
            label2.Text = "Đề tài:";
            // 
            // btnXemKetQua
            // 
            btnXemKetQua.BackColor = Color.FromArgb(39, 174, 96);
            btnXemKetQua.FlatStyle = FlatStyle.Flat;
            btnXemKetQua.ForeColor = Color.White;
            btnXemKetQua.Location = new Point(655, 78);
            btnXemKetQua.Name = "btnXemKetQua";
            btnXemKetQua.Size = new Size(141, 29);
            btnXemKetQua.TabIndex = 2;
            btnXemKetQua.Text = "Xem kết quả";
            btnXemKetQua.UseVisualStyleBackColor = false;
            btnXemKetQua.Click += btnXemKetQua_Click;
            // 
            // cboHoiDong
            // 
            cboHoiDong.FormattingEnabled = true;
            cboHoiDong.Location = new Point(228, 23);
            cboHoiDong.Name = "cboHoiDong";
            cboHoiDong.Size = new Size(250, 28);
            cboHoiDong.TabIndex = 1;
            cboHoiDong.SelectedIndexChanged += cboHoiDong_SelectedIndexChanged;
            // 
            // lblHoiDong
            // 
            lblHoiDong.AutoSize = true;
            lblHoiDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoiDong.Location = new Point(97, 23);
            lblHoiDong.Name = "lblHoiDong";
            lblHoiDong.Size = new Size(105, 28);
            lblHoiDong.TabIndex = 0;
            lblHoiDong.Text = "Hội đồng:";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(996, 95);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gray;
            label1.Location = new Point(321, 63);
            label1.Name = "label1";
            label1.Size = new Size(358, 28);
            label1.TabIndex = 1;
            label1.Text = "Tổng hợp kết quả bỏ phiếu đánh giá";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(201, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(619, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "KẾT QUẢ ĐÁNH GIÁ HỘI ĐỒNG";
            // 
            // FrmKetQuaDanhGia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(996, 779);
            Controls.Add(pnlRoot);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmKetQuaDanhGia";
            Text = "FrmKetQuaDanhGia";
            Load += FrmKetQuaDanhGia_Load;
            pnlRoot.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlMain.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKetQuaDanhGia).EndInit();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRoot;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label label1;
        private Panel pnlMain;
        private Panel pnlFilter;
        private Button btnXemKetQua;
        private ComboBox cboHoiDong;
        private Label lblHoiDong;
        private Panel pnlFooter;
        private DataGridView dgvKetQuaDanhGia;
        private Label lblThongQua;
        private Label lblTongPhieu;
        private GroupBox groupBox1;
        private TextBox txtNhiemVu;
        private Label labelNhiemvu;
        private TextBox txtDeTai;
        private Label label2;
        private Button btnLuuDanhGia;
        private RadioButton rdoKhongThongQua;
        private RadioButton rdoThongQua;
        private Label lblKetLuan;
        private DataGridViewTextBoxColumn colMaHoiDong;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colMaCB;
        private DataGridViewTextBoxColumn colTongPhieu;
        private DataGridViewTextBoxColumn colChucDanhHoiDong;
        private DataGridViewTextBoxColumn colKetQua;
    }
}