namespace LoginRegisterWinform
{
    partial class FrmCongBoKhoaHoc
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            dgvCongBo = new DataGridView();
            colMaCBKH = new DataGridViewTextBoxColumn();
            colTieuDe = new DataGridViewTextBoxColumn();
            colLoaiHinhMa = new DataGridViewTextBoxColumn();
            colTenLoaiHinh = new DataGridViewTextBoxColumn();
            colLinhVuc = new DataGridViewTextBoxColumn();
            colNam = new DataGridViewTextBoxColumn();
            colTuKhoa = new DataGridViewTextBoxColumn();
            colNgonNgu = new DataGridViewTextBoxColumn();
            colNgayXB = new DataGridViewTextBoxColumn();
            colGioKH = new DataGridViewTextBoxColumn();
            colXepHang = new DataGridViewTextBoxColumn();
            colDOI = new DataGridViewTextBoxColumn();
            colTenNguon = new DataGridViewTextBoxColumn();
            colISSN = new DataGridViewTextBoxColumn();
            colNgayToChuc = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            lblTitle = new Label();
            panel2 = new Panel();
            pnlContent = new Panel();
            tabThongTinCongBo = new TabControl();
            tabThongTinChung = new TabPage();
            panelRowTitle = new Panel();
            numGio = new NumericUpDown();
            numNam = new NumericUpDown();
            lblGio = new Label();
            dtNgayXB = new DateTimePicker();
            cbNgonNgu = new ComboBox();
            txtTuKhoa = new TextBox();
            lblNgayXB = new Label();
            lblNgonNgu = new Label();
            lblTukhoa = new Label();
            lblNam = new Label();
            txtLinhVuc = new TextBox();
            lblLinhvuc = new Label();
            cbLoai = new ComboBox();
            lblLoai = new Label();
            txtTieuDe = new TextBox();
            lblTieuDe = new Label();
            tabTacGia = new TabPage();
            panel6 = new Panel();
            cbVaiTro = new ComboBox();
            btnXoaTacGia = new Button();
            btnThemTacGia = new Button();
            numTyLe = new NumericUpDown();
            cbGiangVien = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel5 = new Panel();
            dgvTacGia = new DataGridView();
            colHoTen = new DataGridViewTextBoxColumn();
            colDonViCongTac = new DataGridViewTextBoxColumn();
            colHocHam = new DataGridViewTextBoxColumn();
            colHocVi = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            colTyLeDongGop = new DataGridViewTextBoxColumn();
            panel4 = new Panel();
            label5 = new Label();
            lblTongTyLe = new Label();
            label4 = new Label();
            tabTapChiHoiNghi = new TabPage();
            tabThongTin = new TabControl();
            tabTapChi = new TabPage();
            txtDoi_TapChi = new TextBox();
            label7 = new Label();
            txtXepHang_TapChi = new TextBox();
            txtISSN = new TextBox();
            txtTenTapChi = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label6 = new Label();
            tabHoiNghi = new TabPage();
            txtDOI_HoiNghi = new TextBox();
            txtDiaDiem = new TextBox();
            txtISBN = new TextBox();
            txtTenHoiNghi = new TextBox();
            txtNhaXB = new TextBox();
            label10 = new Label();
            dtpNgayToChuc = new DateTimePicker();
            label11 = new Label();
            label15 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            panel3 = new Panel();
            btnHuy = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCongBo).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlContent.SuspendLayout();
            tabThongTinCongBo.SuspendLayout();
            tabThongTinChung.SuspendLayout();
            panelRowTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            tabTacGia.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTyLe).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).BeginInit();
            panel4.SuspendLayout();
            tabTapChiHoiNghi.SuspendLayout();
            tabThongTin.SuspendLayout();
            tabTapChi.SuspendLayout();
            tabHoiNghi.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCongBo
            // 
            dgvCongBo.AllowUserToAddRows = false;
            dgvCongBo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCongBo.BackgroundColor = Color.Snow;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 244, 246);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCongBo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCongBo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongBo.Columns.AddRange(new DataGridViewColumn[] { colMaCBKH, colTieuDe, colLoaiHinhMa, colTenLoaiHinh, colLinhVuc, colNam, colTuKhoa, colNgonNgu, colNgayXB, colGioKH, colXepHang, colDOI, colTenNguon, colISSN, colNgayToChuc });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvCongBo.DefaultCellStyle = dataGridViewCellStyle4;
            dgvCongBo.Dock = DockStyle.Fill;
            dgvCongBo.EnableHeadersVisualStyles = false;
            dgvCongBo.GridColor = Color.FromArgb(229, 231, 235);
            dgvCongBo.Location = new Point(10, 10);
            dgvCongBo.MultiSelect = false;
            dgvCongBo.Name = "dgvCongBo";
            dgvCongBo.RowHeadersVisible = false;
            dgvCongBo.RowHeadersWidth = 51;
            dgvCongBo.ScrollBars = ScrollBars.Vertical;
            dgvCongBo.Size = new Size(1261, 257);
            dgvCongBo.TabIndex = 4;
            dgvCongBo.CellClick += dgvCongBo_CellClick;
            // 
            // colMaCBKH
            // 
            colMaCBKH.DataPropertyName = "MaCBKH";
            colMaCBKH.HeaderText = "Mã";
            colMaCBKH.MinimumWidth = 6;
            colMaCBKH.Name = "colMaCBKH";
            colMaCBKH.ReadOnly = true;
            // 
            // colTieuDe
            // 
            colTieuDe.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTieuDe.DataPropertyName = "TieuDe";
            colTieuDe.HeaderText = "Tiêu đề";
            colTieuDe.MinimumWidth = 6;
            colTieuDe.Name = "colTieuDe";
            colTieuDe.ReadOnly = true;
            // 
            // colLoaiHinhMa
            // 
            colLoaiHinhMa.DataPropertyName = "LoaiHinh";
            colLoaiHinhMa.HeaderText = "Loại";
            colLoaiHinhMa.MinimumWidth = 6;
            colLoaiHinhMa.Name = "colLoaiHinhMa";
            colLoaiHinhMa.ReadOnly = true;
            colLoaiHinhMa.Visible = false;
            // 
            // colTenLoaiHinh
            // 
            colTenLoaiHinh.DataPropertyName = "TenLoaiHinh";
            colTenLoaiHinh.HeaderText = "Loại";
            colTenLoaiHinh.MinimumWidth = 6;
            colTenLoaiHinh.Name = "colTenLoaiHinh";
            // 
            // colLinhVuc
            // 
            colLinhVuc.DataPropertyName = "LinhVuc";
            colLinhVuc.HeaderText = "Lĩnh vực";
            colLinhVuc.MinimumWidth = 6;
            colLinhVuc.Name = "colLinhVuc";
            colLinhVuc.ReadOnly = true;
            // 
            // colNam
            // 
            colNam.DataPropertyName = "NamCongBo";
            colNam.HeaderText = "Năm";
            colNam.MinimumWidth = 6;
            colNam.Name = "colNam";
            colNam.ReadOnly = true;
            // 
            // colTuKhoa
            // 
            colTuKhoa.DataPropertyName = "TuKhoa";
            colTuKhoa.HeaderText = "Từ khóa";
            colTuKhoa.MinimumWidth = 6;
            colTuKhoa.Name = "colTuKhoa";
            // 
            // colNgonNgu
            // 
            colNgonNgu.DataPropertyName = "NgonNgu";
            colNgonNgu.HeaderText = "Ngôn ngữ";
            colNgonNgu.MinimumWidth = 6;
            colNgonNgu.Name = "colNgonNgu";
            // 
            // colNgayXB
            // 
            colNgayXB.DataPropertyName = "NgayXuatBan";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            colNgayXB.DefaultCellStyle = dataGridViewCellStyle2;
            colNgayXB.HeaderText = " Ngày XB";
            colNgayXB.MinimumWidth = 6;
            colNgayXB.Name = "colNgayXB";
            // 
            // colGioKH
            // 
            colGioKH.DataPropertyName = "GioKhoaHoc";
            colGioKH.HeaderText = "Giờ";
            colGioKH.MinimumWidth = 6;
            colGioKH.Name = "colGioKH";
            colGioKH.ReadOnly = true;
            // 
            // colXepHang
            // 
            colXepHang.DataPropertyName = "XepHang_NXB";
            colXepHang.HeaderText = "Xếp Hạng/NXB";
            colXepHang.MinimumWidth = 6;
            colXepHang.Name = "colXepHang";
            // 
            // colDOI
            // 
            colDOI.DataPropertyName = "DOI";
            colDOI.HeaderText = "DOI";
            colDOI.MinimumWidth = 6;
            colDOI.Name = "colDOI";
            // 
            // colTenNguon
            // 
            colTenNguon.DataPropertyName = "TenNguon";
            colTenNguon.HeaderText = "Tạp Chí/ Hội Nghị";
            colTenNguon.MinimumWidth = 6;
            colTenNguon.Name = "colTenNguon";
            // 
            // colISSN
            // 
            colISSN.DataPropertyName = "ISSN_ISBN";
            colISSN.HeaderText = "ISSN/ISBN";
            colISSN.MinimumWidth = 6;
            colISSN.Name = "colISSN";
            // 
            // colNgayToChuc
            // 
            colNgayToChuc.DataPropertyName = "NgayToChuc";
            dataGridViewCellStyle3.Format = "d";
            dataGridViewCellStyle3.NullValue = null;
            colNgayToChuc.DefaultCellStyle = dataGridViewCellStyle3;
            colNgayToChuc.HeaderText = "Ngày Tổ Chức";
            colNgayToChuc.MinimumWidth = 6;
            colNgayToChuc.Name = "colNgayToChuc";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 94, 32);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1281, 125);
            panel1.TabIndex = 5;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(480, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(467, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CÔNG BỐ KHOA HỌC";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvCongBo);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 125);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(1281, 277);
            panel2.TabIndex = 6;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(tabThongTinCongBo);
            pnlContent.Controls.Add(panel3);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 402);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(15);
            pnlContent.Size = new Size(1281, 798);
            pnlContent.TabIndex = 7;
            // 
            // tabThongTinCongBo
            // 
            tabThongTinCongBo.Controls.Add(tabThongTinChung);
            tabThongTinCongBo.Controls.Add(tabTacGia);
            tabThongTinCongBo.Controls.Add(tabTapChiHoiNghi);
            tabThongTinCongBo.Dock = DockStyle.Fill;
            tabThongTinCongBo.Location = new Point(15, 15);
            tabThongTinCongBo.Name = "tabThongTinCongBo";
            tabThongTinCongBo.SelectedIndex = 0;
            tabThongTinCongBo.Size = new Size(1251, 710);
            tabThongTinCongBo.TabIndex = 4;
            // 
            // tabThongTinChung
            // 
            tabThongTinChung.Controls.Add(panelRowTitle);
            tabThongTinChung.Location = new Point(4, 29);
            tabThongTinChung.Name = "tabThongTinChung";
            tabThongTinChung.Padding = new Padding(3);
            tabThongTinChung.Size = new Size(1243, 677);
            tabThongTinChung.TabIndex = 0;
            tabThongTinChung.Text = "Thông tin công bố ";
            tabThongTinChung.UseVisualStyleBackColor = true;
            // 
            // panelRowTitle
            // 
            panelRowTitle.BackColor = Color.Transparent;
            panelRowTitle.Controls.Add(numGio);
            panelRowTitle.Controls.Add(numNam);
            panelRowTitle.Controls.Add(lblGio);
            panelRowTitle.Controls.Add(dtNgayXB);
            panelRowTitle.Controls.Add(cbNgonNgu);
            panelRowTitle.Controls.Add(txtTuKhoa);
            panelRowTitle.Controls.Add(lblNgayXB);
            panelRowTitle.Controls.Add(lblNgonNgu);
            panelRowTitle.Controls.Add(lblTukhoa);
            panelRowTitle.Controls.Add(lblNam);
            panelRowTitle.Controls.Add(txtLinhVuc);
            panelRowTitle.Controls.Add(lblLinhvuc);
            panelRowTitle.Controls.Add(cbLoai);
            panelRowTitle.Controls.Add(lblLoai);
            panelRowTitle.Controls.Add(txtTieuDe);
            panelRowTitle.Controls.Add(lblTieuDe);
            panelRowTitle.Dock = DockStyle.Fill;
            panelRowTitle.Location = new Point(3, 3);
            panelRowTitle.Name = "panelRowTitle";
            panelRowTitle.Padding = new Padding(0, 5, 0, 5);
            panelRowTitle.Size = new Size(1237, 671);
            panelRowTitle.TabIndex = 1;
            // 
            // numGio
            // 
            numGio.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numGio.Location = new Point(194, 604);
            numGio.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numGio.Name = "numGio";
            numGio.Size = new Size(150, 38);
            numGio.TabIndex = 17;
            // 
            // numNam
            // 
            numNam.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numNam.Location = new Point(194, 279);
            numNam.Maximum = new decimal(new int[] { 4000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(170, 38);
            numNam.TabIndex = 16;
            // 
            // lblGio
            // 
            lblGio.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblGio.Location = new Point(35, 589);
            lblGio.Name = "lblGio";
            lblGio.Size = new Size(114, 60);
            lblGio.TabIndex = 15;
            lblGio.Text = "Giờ";
            lblGio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtNgayXB
            // 
            dtNgayXB.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtNgayXB.Location = new Point(194, 522);
            dtNgayXB.Name = "dtNgayXB";
            dtNgayXB.Size = new Size(324, 38);
            dtNgayXB.TabIndex = 13;
            // 
            // cbNgonNgu
            // 
            cbNgonNgu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbNgonNgu.FormattingEnabled = true;
            cbNgonNgu.Location = new Point(194, 430);
            cbNgonNgu.Name = "cbNgonNgu";
            cbNgonNgu.Size = new Size(271, 39);
            cbNgonNgu.TabIndex = 12;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTuKhoa.Location = new Point(194, 346);
            txtTuKhoa.Margin = new Padding(0);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.Size = new Size(588, 38);
            txtTuKhoa.TabIndex = 11;
            // 
            // lblNgayXB
            // 
            lblNgayXB.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblNgayXB.Location = new Point(14, 511);
            lblNgayXB.Name = "lblNgayXB";
            lblNgayXB.Size = new Size(166, 60);
            lblNgayXB.TabIndex = 10;
            lblNgayXB.Text = "Ngày XB";
            lblNgayXB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNgonNgu
            // 
            lblNgonNgu.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblNgonNgu.Location = new Point(11, 418);
            lblNgonNgu.Name = "lblNgonNgu";
            lblNgonNgu.Size = new Size(190, 56);
            lblNgonNgu.TabIndex = 9;
            lblNgonNgu.Text = "Ngôn ngữ";
            lblNgonNgu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTukhoa
            // 
            lblTukhoa.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTukhoa.Location = new Point(14, 333);
            lblTukhoa.Name = "lblTukhoa";
            lblTukhoa.Size = new Size(187, 58);
            lblTukhoa.TabIndex = 8;
            lblTukhoa.Text = "Từ khóa";
            lblTukhoa.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNam
            // 
            lblNam.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblNam.Location = new Point(35, 265);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(142, 58);
            lblNam.TabIndex = 7;
            lblNam.Text = "Năm";
            lblNam.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtLinhVuc
            // 
            txtLinhVuc.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLinhVuc.Location = new Point(194, 197);
            txtLinhVuc.Margin = new Padding(0);
            txtLinhVuc.Name = "txtLinhVuc";
            txtLinhVuc.Size = new Size(745, 38);
            txtLinhVuc.TabIndex = 5;
            // 
            // lblLinhvuc
            // 
            lblLinhvuc.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblLinhvuc.Location = new Point(35, 188);
            lblLinhvuc.Name = "lblLinhvuc";
            lblLinhvuc.Size = new Size(156, 51);
            lblLinhvuc.TabIndex = 4;
            lblLinhvuc.Text = "Lĩnh vực";
            lblLinhvuc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cbLoai
            // 
            cbLoai.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbLoai.FormattingEnabled = true;
            cbLoai.Location = new Point(194, 111);
            cbLoai.Name = "cbLoai";
            cbLoai.Size = new Size(488, 39);
            cbLoai.TabIndex = 3;
            // 
            // lblLoai
            // 
            lblLoai.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblLoai.Location = new Point(35, 100);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(127, 54);
            lblLoai.TabIndex = 2;
            lblLoai.Text = "Loại";
            lblLoai.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTieuDe
            // 
            txtTieuDe.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTieuDe.Location = new Point(194, 29);
            txtTieuDe.Margin = new Padding(0);
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(1337, 38);
            txtTieuDe.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTieuDe.Location = new Point(35, 23);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(156, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Tiêu đề";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabTacGia
            // 
            tabTacGia.Controls.Add(panel6);
            tabTacGia.Controls.Add(panel5);
            tabTacGia.Controls.Add(panel4);
            tabTacGia.Location = new Point(4, 29);
            tabTacGia.Name = "tabTacGia";
            tabTacGia.Padding = new Padding(3);
            tabTacGia.Size = new Size(1243, 677);
            tabTacGia.TabIndex = 1;
            tabTacGia.Text = "Tác giả";
            tabTacGia.UseVisualStyleBackColor = true;
            // 
            // panel6
            // 
            panel6.Controls.Add(cbVaiTro);
            panel6.Controls.Add(btnXoaTacGia);
            panel6.Controls.Add(btnThemTacGia);
            panel6.Controls.Add(numTyLe);
            panel6.Controls.Add(cbGiangVien);
            panel6.Controls.Add(label3);
            panel6.Controls.Add(label2);
            panel6.Controls.Add(label1);
            panel6.Dock = DockStyle.Left;
            panel6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(401, 598);
            panel6.TabIndex = 11;
            // 
            // cbVaiTro
            // 
            cbVaiTro.Font = new Font("Segoe UI", 16.2F);
            cbVaiTro.FormattingEnabled = true;
            cbVaiTro.Location = new Point(99, 124);
            cbVaiTro.Name = "cbVaiTro";
            cbVaiTro.Size = new Size(299, 45);
            cbVaiTro.TabIndex = 16;
            // 
            // btnXoaTacGia
            // 
            btnXoaTacGia.Font = new Font("Segoe UI", 12F);
            btnXoaTacGia.Location = new Point(28, 471);
            btnXoaTacGia.Name = "btnXoaTacGia";
            btnXoaTacGia.Size = new Size(229, 88);
            btnXoaTacGia.TabIndex = 15;
            btnXoaTacGia.Text = "Xóa tác giả";
            btnXoaTacGia.UseVisualStyleBackColor = true;
            btnXoaTacGia.Click += btnXoaTacGia_Click;
            // 
            // btnThemTacGia
            // 
            btnThemTacGia.Font = new Font("Segoe UI", 12F);
            btnThemTacGia.Location = new Point(28, 377);
            btnThemTacGia.Name = "btnThemTacGia";
            btnThemTacGia.Size = new Size(229, 88);
            btnThemTacGia.TabIndex = 14;
            btnThemTacGia.Text = "Thêm tác giả";
            btnThemTacGia.UseVisualStyleBackColor = true;
            btnThemTacGia.Click += btnThemTacGia_Click;
            // 
            // numTyLe
            // 
            numTyLe.Font = new Font("Segoe UI", 16.2F);
            numTyLe.Location = new Point(188, 232);
            numTyLe.Name = "numTyLe";
            numTyLe.Size = new Size(151, 43);
            numTyLe.TabIndex = 13;
            // 
            // cbGiangVien
            // 
            cbGiangVien.Font = new Font("Segoe UI", 16.2F);
            cbGiangVien.FormattingEnabled = true;
            cbGiangVien.Location = new Point(162, 24);
            cbGiangVien.Name = "cbGiangVien";
            cbGiangVien.Size = new Size(236, 45);
            cbGiangVien.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F);
            label3.Location = new Point(14, 239);
            label3.Name = "label3";
            label3.Size = new Size(168, 31);
            label3.TabIndex = 10;
            label3.Text = "Tỷ lệ đóng góp";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F);
            label2.Location = new Point(14, 132);
            label2.Name = "label2";
            label2.Size = new Size(79, 31);
            label2.TabIndex = 9;
            label2.Text = "Vai trò";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F);
            label1.Location = new Point(14, 30);
            label1.Name = "label1";
            label1.Size = new Size(123, 31);
            label1.TabIndex = 8;
            label1.Text = "Giảng viên";
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvTacGia);
            panel5.Dock = DockStyle.Right;
            panel5.Location = new Point(440, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(800, 598);
            panel5.TabIndex = 10;
            // 
            // dgvTacGia
            // 
            dgvTacGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTacGia.Columns.AddRange(new DataGridViewColumn[] { colHoTen, colDonViCongTac, colHocHam, colHocVi, colVaiTro, colTyLeDongGop });
            dgvTacGia.Dock = DockStyle.Fill;
            dgvTacGia.Location = new Point(0, 0);
            dgvTacGia.Name = "dgvTacGia";
            dgvTacGia.RowHeadersWidth = 51;
            dgvTacGia.Size = new Size(800, 598);
            dgvTacGia.TabIndex = 8;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            colHoTen.Width = 125;
            // 
            // colDonViCongTac
            // 
            colDonViCongTac.DataPropertyName = "DonViCongTac";
            colDonViCongTac.HeaderText = "Đơn vị công tác";
            colDonViCongTac.MinimumWidth = 6;
            colDonViCongTac.Name = "colDonViCongTac";
            colDonViCongTac.ReadOnly = true;
            colDonViCongTac.Width = 125;
            // 
            // colHocHam
            // 
            colHocHam.DataPropertyName = "HocHam";
            colHocHam.HeaderText = "Học hàm";
            colHocHam.MinimumWidth = 6;
            colHocHam.Name = "colHocHam";
            colHocHam.ReadOnly = true;
            colHocHam.Width = 125;
            // 
            // colHocVi
            // 
            colHocVi.DataPropertyName = "HocVi";
            colHocVi.HeaderText = "Học vị";
            colHocVi.MinimumWidth = 6;
            colHocVi.Name = "colHocVi";
            colHocVi.ReadOnly = true;
            colHocVi.Width = 125;
            // 
            // colVaiTro
            // 
            colVaiTro.DataPropertyName = "VaiTro";
            colVaiTro.HeaderText = "Vai trò";
            colVaiTro.MinimumWidth = 6;
            colVaiTro.Name = "colVaiTro";
            colVaiTro.ReadOnly = true;
            colVaiTro.Width = 125;
            // 
            // colTyLeDongGop
            // 
            colTyLeDongGop.DataPropertyName = "TyLeDongGop";
            colTyLeDongGop.HeaderText = "Tỷ lệ đóng góp ";
            colTyLeDongGop.MinimumWidth = 6;
            colTyLeDongGop.Name = "colTyLeDongGop";
            colTyLeDongGop.ReadOnly = true;
            colTyLeDongGop.Width = 125;
            // 
            // panel4
            // 
            panel4.Controls.Add(label5);
            panel4.Controls.Add(lblTongTyLe);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(3, 601);
            panel4.Name = "panel4";
            panel4.Size = new Size(1237, 73);
            panel4.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F);
            label5.Location = new Point(435, 18);
            label5.Name = "label5";
            label5.Size = new Size(43, 41);
            label5.TabIndex = 5;
            label5.Text = "%";
            // 
            // lblTongTyLe
            // 
            lblTongTyLe.AutoSize = true;
            lblTongTyLe.Font = new Font("Segoe UI", 18F);
            lblTongTyLe.Location = new Point(320, 18);
            lblTongTyLe.Name = "lblTongTyLe";
            lblTongTyLe.Size = new Size(0, 41);
            lblTongTyLe.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F);
            label4.Location = new Point(33, 18);
            label4.Name = "label4";
            label4.Size = new Size(268, 41);
            label4.TabIndex = 3;
            label4.Text = "Tổng % đóng góp:";
            // 
            // tabTapChiHoiNghi
            // 
            tabTapChiHoiNghi.Controls.Add(tabThongTin);
            tabTapChiHoiNghi.Location = new Point(4, 29);
            tabTapChiHoiNghi.Name = "tabTapChiHoiNghi";
            tabTapChiHoiNghi.Size = new Size(1243, 677);
            tabTapChiHoiNghi.TabIndex = 2;
            tabTapChiHoiNghi.Text = "Tạp chí / Hội nghị";
            tabTapChiHoiNghi.UseVisualStyleBackColor = true;
            // 
            // tabThongTin
            // 
            tabThongTin.Controls.Add(tabTapChi);
            tabThongTin.Controls.Add(tabHoiNghi);
            tabThongTin.Dock = DockStyle.Fill;
            tabThongTin.Location = new Point(0, 0);
            tabThongTin.Name = "tabThongTin";
            tabThongTin.SelectedIndex = 0;
            tabThongTin.Size = new Size(1243, 677);
            tabThongTin.TabIndex = 8;
            tabThongTin.SelectedIndexChanged += tabThongTin_SelectedIndexChanged;
            // 
            // tabTapChi
            // 
            tabTapChi.Controls.Add(txtDoi_TapChi);
            tabTapChi.Controls.Add(label7);
            tabTapChi.Controls.Add(txtXepHang_TapChi);
            tabTapChi.Controls.Add(txtISSN);
            tabTapChi.Controls.Add(txtTenTapChi);
            tabTapChi.Controls.Add(label9);
            tabTapChi.Controls.Add(label8);
            tabTapChi.Controls.Add(label6);
            tabTapChi.Location = new Point(4, 29);
            tabTapChi.Name = "tabTapChi";
            tabTapChi.Padding = new Padding(3);
            tabTapChi.Size = new Size(1235, 644);
            tabTapChi.TabIndex = 0;
            tabTapChi.Text = "Tạp Chí";
            tabTapChi.UseVisualStyleBackColor = true;
            // 
            // txtDoi_TapChi
            // 
            txtDoi_TapChi.Font = new Font("Segoe UI", 19.8000011F);
            txtDoi_TapChi.Location = new Point(317, 259);
            txtDoi_TapChi.Name = "txtDoi_TapChi";
            txtDoi_TapChi.Size = new Size(435, 51);
            txtDoi_TapChi.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 19.8000011F);
            label7.Location = new Point(57, 148);
            label7.Name = "label7";
            label7.Size = new Size(90, 46);
            label7.TabIndex = 2;
            label7.Text = "ISSN";
            // 
            // txtXepHang_TapChi
            // 
            txtXepHang_TapChi.Font = new Font("Segoe UI", 19.8000011F);
            txtXepHang_TapChi.Location = new Point(317, 350);
            txtXepHang_TapChi.Name = "txtXepHang_TapChi";
            txtXepHang_TapChi.Size = new Size(435, 51);
            txtXepHang_TapChi.TabIndex = 7;
            // 
            // txtISSN
            // 
            txtISSN.Font = new Font("Segoe UI", 19.8000011F);
            txtISSN.Location = new Point(317, 148);
            txtISSN.Name = "txtISSN";
            txtISSN.Size = new Size(435, 51);
            txtISSN.TabIndex = 3;
            // 
            // txtTenTapChi
            // 
            txtTenTapChi.Font = new Font("Segoe UI", 19.8000011F);
            txtTenTapChi.Location = new Point(317, 46);
            txtTenTapChi.Name = "txtTenTapChi";
            txtTenTapChi.Size = new Size(435, 51);
            txtTenTapChi.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 19.8000011F);
            label9.Location = new Point(57, 262);
            label9.Name = "label9";
            label9.Size = new Size(79, 46);
            label9.TabIndex = 6;
            label9.Text = "DOI";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 19.8000011F);
            label8.Location = new Point(57, 350);
            label8.Name = "label8";
            label8.Size = new Size(162, 46);
            label8.TabIndex = 4;
            label8.Text = "Xếp hạng";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 19.8000011F);
            label6.Location = new Point(47, 46);
            label6.Name = "label6";
            label6.Size = new Size(182, 46);
            label6.TabIndex = 0;
            label6.Text = "Tên tạp chí";
            // 
            // tabHoiNghi
            // 
            tabHoiNghi.Controls.Add(txtDOI_HoiNghi);
            tabHoiNghi.Controls.Add(txtDiaDiem);
            tabHoiNghi.Controls.Add(txtISBN);
            tabHoiNghi.Controls.Add(txtTenHoiNghi);
            tabHoiNghi.Controls.Add(txtNhaXB);
            tabHoiNghi.Controls.Add(label10);
            tabHoiNghi.Controls.Add(dtpNgayToChuc);
            tabHoiNghi.Controls.Add(label11);
            tabHoiNghi.Controls.Add(label15);
            tabHoiNghi.Controls.Add(label12);
            tabHoiNghi.Controls.Add(label13);
            tabHoiNghi.Controls.Add(label14);
            tabHoiNghi.Location = new Point(4, 29);
            tabHoiNghi.Name = "tabHoiNghi";
            tabHoiNghi.Padding = new Padding(3);
            tabHoiNghi.Size = new Size(1235, 644);
            tabHoiNghi.TabIndex = 1;
            tabHoiNghi.Text = "Hội Nghị";
            tabHoiNghi.UseVisualStyleBackColor = true;
            // 
            // txtDOI_HoiNghi
            // 
            txtDOI_HoiNghi.Font = new Font("Segoe UI", 18F);
            txtDOI_HoiNghi.Location = new Point(438, 395);
            txtDOI_HoiNghi.Name = "txtDOI_HoiNghi";
            txtDOI_HoiNghi.Size = new Size(371, 47);
            txtDOI_HoiNghi.TabIndex = 11;
            // 
            // txtDiaDiem
            // 
            txtDiaDiem.Font = new Font("Segoe UI", 18F);
            txtDiaDiem.Location = new Point(438, 181);
            txtDiaDiem.Name = "txtDiaDiem";
            txtDiaDiem.Size = new Size(371, 47);
            txtDiaDiem.TabIndex = 8;
            // 
            // txtISBN
            // 
            txtISBN.Font = new Font("Segoe UI", 18F);
            txtISBN.Location = new Point(438, 324);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(371, 47);
            txtISBN.TabIndex = 10;
            // 
            // txtTenHoiNghi
            // 
            txtTenHoiNghi.Font = new Font("Segoe UI", 18F);
            txtTenHoiNghi.Location = new Point(438, 37);
            txtTenHoiNghi.Name = "txtTenHoiNghi";
            txtTenHoiNghi.Size = new Size(371, 47);
            txtTenHoiNghi.TabIndex = 6;
            // 
            // txtNhaXB
            // 
            txtNhaXB.Font = new Font("Segoe UI", 18F);
            txtNhaXB.Location = new Point(438, 253);
            txtNhaXB.Name = "txtNhaXB";
            txtNhaXB.Size = new Size(371, 47);
            txtNhaXB.TabIndex = 9;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F);
            label10.Location = new Point(37, 33);
            label10.Name = "label10";
            label10.Size = new Size(181, 41);
            label10.TabIndex = 0;
            label10.Text = "Tên hội nghị";
            // 
            // dtpNgayToChuc
            // 
            dtpNgayToChuc.Font = new Font("Segoe UI", 18F);
            dtpNgayToChuc.Location = new Point(438, 104);
            dtpNgayToChuc.Name = "dtpNgayToChuc";
            dtpNgayToChuc.Size = new Size(371, 47);
            dtpNgayToChuc.TabIndex = 7;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F);
            label11.Location = new Point(37, 104);
            label11.Name = "label11";
            label11.Size = new Size(248, 41);
            label11.TabIndex = 1;
            label11.Text = "Thời gian tổ chức";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 18F);
            label15.Location = new Point(44, 395);
            label15.Name = "label15";
            label15.Size = new Size(70, 41);
            label15.TabIndex = 5;
            label15.Text = "DOI";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 18F);
            label12.Location = new Point(44, 181);
            label12.Name = "label12";
            label12.Size = new Size(136, 41);
            label12.TabIndex = 2;
            label12.Text = "Địa điểm";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 18F);
            label13.Location = new Point(44, 253);
            label13.Name = "label13";
            label13.Size = new Size(194, 41);
            label13.TabIndex = 3;
            label13.Text = "Nhà xuất bản";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 18F);
            label14.Location = new Point(44, 324);
            label14.Name = "label14";
            label14.Size = new Size(81, 41);
            label14.TabIndex = 4;
            label14.Text = "ISBN";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnHuy);
            panel3.Controls.Add(btnXoa);
            panel3.Controls.Add(btnSua);
            panel3.Controls.Add(btnThem);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(15, 725);
            panel3.Name = "panel3";
            panel3.Size = new Size(1251, 58);
            panel3.TabIndex = 2;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(881, 6);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 27);
            btnHuy.TabIndex = 3;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1081, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 27);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "🗑 Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(981, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 27);
            btnSua.TabIndex = 1;
            btnSua.Text = "✎ Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(776, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 27);
            btnThem.TabIndex = 0;
            btnThem.Text = "+ Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // FrmCongBoKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1281, 1200);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCongBoKhoaHoc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCongBoKhoaHoc";
            WindowState = FormWindowState.Maximized;
            Load += FrmCongBoKhoaHoc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCongBo).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            tabThongTinCongBo.ResumeLayout(false);
            tabThongTinChung.ResumeLayout(false);
            panelRowTitle.ResumeLayout(false);
            panelRowTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            tabTacGia.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTyLe).EndInit();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tabTapChiHoiNghi.ResumeLayout(false);
            tabThongTin.ResumeLayout(false);
            tabTapChi.ResumeLayout(false);
            tabTapChi.PerformLayout();
            tabHoiNghi.ResumeLayout(false);
            tabHoiNghi.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCongBo;
        private Panel panel1;
        private Label lblTitle;
        private Panel panel2;
        private Panel pnlContent;
        private Panel panelRowTitle;
        private Panel panel3;
        private Label lblTieuDe;
        private TextBox txtTieuDe;
        private TextBox txtLinhVuc;
        private Label lblLinhvuc;
        private ComboBox cbLoai;
        private Label lblLoai;
        private Label lblNgayXB;
        private Label lblNgonNgu;
        private Label lblTukhoa;
        private Label lblNam;
        private TextBox txtTuKhoa;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DateTimePicker dtNgayXB;
        private ComboBox cbNgonNgu;
        private NumericUpDown numGio;
        private NumericUpDown numNam;
        private Label lblGio;
        private TabControl tabThongTinCongBo;
        private TabPage tabThongTinChung;
        private TabPage tabTacGia;
        private TabPage tabTapChiHoiNghi;
        private DataGridView dgvTacGia;
        private Panel panel5;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colDonViCongTac;
        private DataGridViewTextBoxColumn colHocHam;
        private DataGridViewTextBoxColumn colHocVi;
        private DataGridViewTextBoxColumn colVaiTro;
        private DataGridViewTextBoxColumn colTyLeDongGop;
        private Panel panel6;
        private Button btnXoaTacGia;
        private Button btnThemTacGia;
        private NumericUpDown numTyLe;
        private ComboBox cbGiangVien;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel4;
        private Label label5;
        private Label lblTongTyLe;
        private Label label4;
        private Button btnHuy;
        private ComboBox cbVaiTro;
        private DataGridViewTextBoxColumn colMaCBKH;
        private DataGridViewTextBoxColumn colTieuDe;
        private DataGridViewTextBoxColumn colLoaiHinhMa;
        private DataGridViewTextBoxColumn colTenLoaiHinh;
        private DataGridViewTextBoxColumn colLinhVuc;
        private DataGridViewTextBoxColumn colNam;
        private DataGridViewTextBoxColumn colTuKhoa;
        private DataGridViewTextBoxColumn colNgonNgu;
        private DataGridViewTextBoxColumn colNgayXB;
        private DataGridViewTextBoxColumn colGioKH;
        private DataGridViewTextBoxColumn colXepHang;
        private DataGridViewTextBoxColumn colDOI;
        private DataGridViewTextBoxColumn colTenNguon;
        private DataGridViewTextBoxColumn colISSN;
        private DataGridViewTextBoxColumn colNgayToChuc;
        private TabControl tabThongTin;
        private TabPage tabTapChi;
        private TextBox txtDoi_TapChi;
        private Label label7;
        private TextBox txtXepHang_TapChi;
        private TextBox txtISSN;
        private TextBox txtTenTapChi;
        private Label label9;
        private Label label8;
        private Label label6;
        private TabPage tabHoiNghi;
        private TextBox txtDOI_HoiNghi;
        private TextBox txtDiaDiem;
        private TextBox txtISBN;
        private TextBox txtTenHoiNghi;
        private TextBox txtNhaXB;
        private Label label10;
        private DateTimePicker dtpNgayToChuc;
        private Label label11;
        private Label label15;
        private Label label12;
        private Label label13;
        private Label label14;
    }
}