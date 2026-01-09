namespace LoginRegisterWinform
{
    partial class FrmSangChe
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
            panel2 = new Panel();
            pnlAction = new Panel();
            btnQuaylai = new Button();
            btnXoa2 = new Button();
            btnCapNhat = new Button();
            btnHuy = new Button();
            btnThem2 = new Button();
            pnlTacGia = new Panel();
            panel6 = new Panel();
            dgvDanhSachSangChe = new DataGridView();
            colMaSC = new DataGridViewTextBoxColumn();
            colNgayNop = new DataGridViewTextBoxColumn();
            colCoQuan = new DataGridViewTextBoxColumn();
            colTenSC = new DataGridViewTextBoxColumn();
            colSoDon = new DataGridViewTextBoxColumn();
            colTinhTrang = new DataGridViewTextBoxColumn();
            panel7 = new Panel();
            label13 = new Label();
            pnlTacGiaLeft = new Panel();
            panel5 = new Panel();
            btnThem = new Button();
            btnXoa = new Button();
            label12 = new Label();
            dgvTacGia = new DataGridView();
            colMaCB = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            pnlThongTin = new Panel();
            panel3 = new Panel();
            pnlVanBang = new Panel();
            dtKetThuc = new DateTimePicker();
            label11 = new Label();
            dtBatDau = new DateTimePicker();
            label10 = new Label();
            dtNgayCongBo = new DateTimePicker();
            label9 = new Label();
            dtNgayCap = new DateTimePicker();
            label8 = new Label();
            label7 = new Label();
            txtSoVanBang = new TextBox();
            panel4 = new Panel();
            label6 = new Label();
            txtVaiTro = new TextBox();
            label15 = new Label();
            label14 = new Label();
            cbGiangVien = new ComboBox();
            cbTinhTrang = new ComboBox();
            label5 = new Label();
            dtNgayNop = new DateTimePicker();
            label3 = new Label();
            txtCoQuanNop = new TextBox();
            lblCoQuan = new Label();
            txtTenSC = new TextBox();
            txtTenSangChe = new Label();
            txtSoDon = new TextBox();
            label2 = new Label();
            txtMaSC = new TextBox();
            label1 = new Label();
            pnlTieude = new Panel();
            label4 = new Label();
            lblTitle = new Label();
            panel1 = new Panel();
            panel2.SuspendLayout();
            pnlAction.SuspendLayout();
            pnlTacGia.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachSangChe).BeginInit();
            panel7.SuspendLayout();
            pnlTacGiaLeft.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).BeginInit();
            pnlThongTin.SuspendLayout();
            panel3.SuspendLayout();
            pnlVanBang.SuspendLayout();
            panel4.SuspendLayout();
            pnlTieude.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(pnlAction);
            panel2.Controls.Add(pnlTacGia);
            panel2.Controls.Add(pnlThongTin);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 90);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(15);
            panel2.Size = new Size(1263, 1063);
            panel2.TabIndex = 2;
            // 
            // pnlAction
            // 
            pnlAction.BackColor = Color.White;
            pnlAction.Controls.Add(btnQuaylai);
            pnlAction.Controls.Add(btnXoa2);
            pnlAction.Controls.Add(btnCapNhat);
            pnlAction.Controls.Add(btnHuy);
            pnlAction.Controls.Add(btnThem2);
            pnlAction.Dock = DockStyle.Bottom;
            pnlAction.Location = new Point(15, 994);
            pnlAction.Name = "pnlAction";
            pnlAction.Size = new Size(1233, 54);
            pnlAction.TabIndex = 2;
            // 
            // btnQuaylai
            // 
            btnQuaylai.BackColor = Color.Gray;
            btnQuaylai.ForeColor = Color.White;
            btnQuaylai.Location = new Point(897, 3);
            btnQuaylai.Name = "btnQuaylai";
            btnQuaylai.Size = new Size(94, 38);
            btnQuaylai.TabIndex = 4;
            btnQuaylai.Text = "Quay lại";
            btnQuaylai.UseVisualStyleBackColor = false;
            btnQuaylai.Click += btnQuaylai_Click;
            // 
            // btnXoa2
            // 
            btnXoa2.BackColor = Color.Red;
            btnXoa2.ForeColor = Color.White;
            btnXoa2.Location = new Point(797, 3);
            btnXoa2.Name = "btnXoa2";
            btnXoa2.Size = new Size(94, 38);
            btnXoa2.TabIndex = 3;
            btnXoa2.Text = "Xóa";
            btnXoa2.UseVisualStyleBackColor = false;
            btnXoa2.Click += btnXoa2_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(255, 128, 0);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(697, 3);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 38);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnSua_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(0, 192, 0);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(597, 3);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 38);
            btnHuy.TabIndex = 1;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnThem2
            // 
            btnThem2.BackColor = Color.Blue;
            btnThem2.ForeColor = Color.White;
            btnThem2.Location = new Point(497, 3);
            btnThem2.Name = "btnThem2";
            btnThem2.Size = new Size(94, 38);
            btnThem2.TabIndex = 0;
            btnThem2.Text = "Thêm";
            btnThem2.UseVisualStyleBackColor = false;
            btnThem2.Click += btnThem2_Click;
            // 
            // pnlTacGia
            // 
            pnlTacGia.BackColor = Color.Transparent;
            pnlTacGia.Controls.Add(panel6);
            pnlTacGia.Controls.Add(pnlTacGiaLeft);
            pnlTacGia.Dock = DockStyle.Fill;
            pnlTacGia.Location = new Point(15, 354);
            pnlTacGia.Name = "pnlTacGia";
            pnlTacGia.Padding = new Padding(10);
            pnlTacGia.Size = new Size(1233, 694);
            pnlTacGia.TabIndex = 1;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(dgvDanhSachSangChe);
            panel6.Controls.Add(panel7);
            panel6.Dock = DockStyle.Right;
            panel6.Location = new Point(456, 10);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(10);
            panel6.Size = new Size(767, 674);
            panel6.TabIndex = 1;
            // 
            // dgvDanhSachSangChe
            // 
            dgvDanhSachSangChe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachSangChe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachSangChe.Columns.AddRange(new DataGridViewColumn[] { colMaSC, colNgayNop, colCoQuan, colTenSC, colSoDon, colTinhTrang });
            dgvDanhSachSangChe.Dock = DockStyle.Fill;
            dgvDanhSachSangChe.Location = new Point(10, 64);
            dgvDanhSachSangChe.Name = "dgvDanhSachSangChe";
            dgvDanhSachSangChe.ReadOnly = true;
            dgvDanhSachSangChe.RowHeadersWidth = 51;
            dgvDanhSachSangChe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachSangChe.Size = new Size(747, 600);
            dgvDanhSachSangChe.TabIndex = 1;
            dgvDanhSachSangChe.CellClick += dgvDanhSachSangChe_CellClick;
            // 
            // colMaSC
            // 
            colMaSC.DataPropertyName = "MaSC";
            colMaSC.HeaderText = "Mã SC";
            colMaSC.MinimumWidth = 6;
            colMaSC.Name = "colMaSC";
            colMaSC.ReadOnly = true;
            // 
            // colNgayNop
            // 
            colNgayNop.DataPropertyName = "NgayNop";
            colNgayNop.HeaderText = "Ngày nộp";
            colNgayNop.MinimumWidth = 6;
            colNgayNop.Name = "colNgayNop";
            colNgayNop.ReadOnly = true;
            // 
            // colCoQuan
            // 
            colCoQuan.DataPropertyName = "CoQuanNop";
            colCoQuan.HeaderText = "Cơ quan nộp";
            colCoQuan.MinimumWidth = 6;
            colCoQuan.Name = "colCoQuan";
            colCoQuan.ReadOnly = true;
            // 
            // colTenSC
            // 
            colTenSC.DataPropertyName = "TenSangChe";
            colTenSC.HeaderText = "Tên SC";
            colTenSC.MinimumWidth = 6;
            colTenSC.Name = "colTenSC";
            colTenSC.ReadOnly = true;
            // 
            // colSoDon
            // 
            colSoDon.DataPropertyName = "SoDonDangKy";
            colSoDon.HeaderText = "Số đơn ĐK";
            colSoDon.MinimumWidth = 6;
            colSoDon.Name = "colSoDon";
            colSoDon.ReadOnly = true;
            // 
            // colTinhTrang
            // 
            colTinhTrang.DataPropertyName = "TinhTrang";
            colTinhTrang.HeaderText = "Tình trạng";
            colTinhTrang.MinimumWidth = 6;
            colTinhTrang.Name = "colTinhTrang";
            colTinhTrang.ReadOnly = true;
            // 
            // panel7
            // 
            panel7.Controls.Add(label13);
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(10, 10);
            panel7.Name = "panel7";
            panel7.Size = new Size(747, 54);
            panel7.TabIndex = 0;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(17, 11);
            label13.Name = "label13";
            label13.Size = new Size(269, 31);
            label13.TabIndex = 0;
            label13.Text = "DANH SÁCH SÁNG CHẾ";
            // 
            // pnlTacGiaLeft
            // 
            pnlTacGiaLeft.BackColor = Color.White;
            pnlTacGiaLeft.BorderStyle = BorderStyle.FixedSingle;
            pnlTacGiaLeft.Controls.Add(panel5);
            pnlTacGiaLeft.Controls.Add(dgvTacGia);
            pnlTacGiaLeft.Dock = DockStyle.Left;
            pnlTacGiaLeft.Location = new Point(10, 10);
            pnlTacGiaLeft.Name = "pnlTacGiaLeft";
            pnlTacGiaLeft.Padding = new Padding(10);
            pnlTacGiaLeft.Size = new Size(440, 674);
            pnlTacGiaLeft.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnThem);
            panel5.Controls.Add(btnXoa);
            panel5.Controls.Add(label12);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(10, 10);
            panel5.Name = "panel5";
            panel5.Size = new Size(418, 53);
            panel5.TabIndex = 2;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(210, 10);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(310, 10);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(4, 10);
            label12.Name = "label12";
            label12.Size = new Size(200, 25);
            label12.TabIndex = 0;
            label12.Text = "DANH SÁCH TÁC GIẢ \r\n";
            // 
            // dgvTacGia
            // 
            dgvTacGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTacGia.Columns.AddRange(new DataGridViewColumn[] { colMaCB, colHoTen, colVaiTro });
            dgvTacGia.Location = new Point(10, 69);
            dgvTacGia.Name = "dgvTacGia";
            dgvTacGia.ReadOnly = true;
            dgvTacGia.RowHeadersWidth = 51;
            dgvTacGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTacGia.Size = new Size(418, 229);
            dgvTacGia.TabIndex = 1;
            dgvTacGia.CellClick += dgvSangChe_CellClick;
            // 
            // colMaCB
            // 
            colMaCB.DataPropertyName = "MaCB";
            colMaCB.HeaderText = "Mã CB";
            colMaCB.MinimumWidth = 6;
            colMaCB.Name = "colMaCB";
            colMaCB.ReadOnly = true;
            colMaCB.Width = 125;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ Tên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            colHoTen.Width = 125;
            // 
            // colVaiTro
            // 
            colVaiTro.DataPropertyName = "VaiTro";
            colVaiTro.HeaderText = "Vai Trò";
            colVaiTro.MinimumWidth = 6;
            colVaiTro.Name = "colVaiTro";
            colVaiTro.ReadOnly = true;
            colVaiTro.Width = 125;
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(panel3);
            pnlThongTin.Controls.Add(pnlTieude);
            pnlThongTin.Dock = DockStyle.Top;
            pnlThongTin.Location = new Point(15, 15);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Padding = new Padding(15);
            pnlThongTin.Size = new Size(1233, 339);
            pnlThongTin.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(pnlVanBang);
            panel3.Controls.Add(txtVaiTro);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label14);
            panel3.Controls.Add(cbGiangVien);
            panel3.Controls.Add(cbTinhTrang);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(dtNgayNop);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(txtCoQuanNop);
            panel3.Controls.Add(lblCoQuan);
            panel3.Controls.Add(txtTenSC);
            panel3.Controls.Add(txtTenSangChe);
            panel3.Controls.Add(txtSoDon);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(txtMaSC);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(15, 66);
            panel3.Name = "panel3";
            panel3.Size = new Size(1203, 258);
            panel3.TabIndex = 11;
            // 
            // pnlVanBang
            // 
            pnlVanBang.BackColor = Color.FromArgb(230, 245, 235);
            pnlVanBang.Controls.Add(dtKetThuc);
            pnlVanBang.Controls.Add(label11);
            pnlVanBang.Controls.Add(dtBatDau);
            pnlVanBang.Controls.Add(label10);
            pnlVanBang.Controls.Add(dtNgayCongBo);
            pnlVanBang.Controls.Add(label9);
            pnlVanBang.Controls.Add(dtNgayCap);
            pnlVanBang.Controls.Add(label8);
            pnlVanBang.Controls.Add(label7);
            pnlVanBang.Controls.Add(txtSoVanBang);
            pnlVanBang.Controls.Add(panel4);
            pnlVanBang.Location = new Point(771, 6);
            pnlVanBang.Name = "pnlVanBang";
            pnlVanBang.Padding = new Padding(10);
            pnlVanBang.Size = new Size(395, 241);
            pnlVanBang.TabIndex = 12;
            pnlVanBang.Visible = false;
            // 
            // dtKetThuc
            // 
            dtKetThuc.Location = new Point(143, 209);
            dtKetThuc.Name = "dtKetThuc";
            dtKetThuc.Size = new Size(239, 27);
            dtKetThuc.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(16, 214);
            label11.Name = "label11";
            label11.Size = new Size(93, 20);
            label11.TabIndex = 9;
            label11.Text = "Hiệu lực đến";
            // 
            // dtBatDau
            // 
            dtBatDau.Location = new Point(143, 177);
            dtBatDau.Name = "dtBatDau";
            dtBatDau.Size = new Size(239, 27);
            dtBatDau.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 177);
            label10.Name = "label10";
            label10.Size = new Size(82, 20);
            label10.TabIndex = 7;
            label10.Text = "Hiệu lực từ";
            // 
            // dtNgayCongBo
            // 
            dtNgayCongBo.Location = new Point(143, 144);
            dtNgayCongBo.Name = "dtNgayCongBo";
            dtNgayCongBo.Size = new Size(239, 27);
            dtNgayCongBo.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(16, 144);
            label9.Name = "label9";
            label9.Size = new Size(103, 20);
            label9.TabIndex = 5;
            label9.Text = "Ngày công bố";
            // 
            // dtNgayCap
            // 
            dtNgayCap.Location = new Point(143, 111);
            dtNgayCap.Name = "dtNgayCap";
            dtNgayCap.Size = new Size(239, 27);
            dtNgayCap.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 111);
            label8.Name = "label8";
            label8.Size = new Size(72, 20);
            label8.TabIndex = 3;
            label8.Text = "Ngày cấp";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 84);
            label7.Name = "label7";
            label7.Size = new Size(91, 20);
            label7.TabIndex = 2;
            label7.Text = "Số văn bằng";
            // 
            // txtSoVanBang
            // 
            txtSoVanBang.Location = new Point(143, 78);
            txtSoVanBang.Name = "txtSoVanBang";
            txtSoVanBang.Size = new Size(239, 27);
            txtSoVanBang.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.Controls.Add(label6);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(10, 10);
            panel4.Name = "panel4";
            panel4.Size = new Size(375, 53);
            panel4.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 15);
            label6.Name = "label6";
            label6.Size = new Size(201, 28);
            label6.TabIndex = 0;
            label6.Text = "VĂN BẰNG BẢO HỘ";
            // 
            // txtVaiTro
            // 
            txtVaiTro.Location = new Point(91, 184);
            txtVaiTro.Name = "txtVaiTro";
            txtVaiTro.Size = new Size(151, 27);
            txtVaiTro.TabIndex = 25;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(10, 184);
            label15.Name = "label15";
            label15.Size = new Size(52, 20);
            label15.TabIndex = 24;
            label15.Text = "Vai trò";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(10, 149);
            label14.Name = "label14";
            label14.Size = new Size(79, 20);
            label14.TabIndex = 23;
            label14.Text = "Giảng viên";
            // 
            // cbGiangVien
            // 
            cbGiangVien.FormattingEnabled = true;
            cbGiangVien.Location = new Point(91, 146);
            cbGiangVien.Name = "cbGiangVien";
            cbGiangVien.Size = new Size(151, 28);
            cbGiangVien.TabIndex = 22;
            cbGiangVien.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cbTinhTrang
            // 
            cbTinhTrang.FormattingEnabled = true;
            cbTinhTrang.Location = new Point(91, 110);
            cbTinhTrang.Name = "cbTinhTrang";
            cbTinhTrang.Size = new Size(582, 28);
            cbTinhTrang.TabIndex = 21;
            cbTinhTrang.SelectedIndexChanged += cboTinhTrang_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 111);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 20;
            label5.Text = "Tình trạng";
            // 
            // dtNgayNop
            // 
            dtNgayNop.Location = new Point(482, 79);
            dtNgayNop.Name = "dtNgayNop";
            dtNgayNop.Size = new Size(191, 27);
            dtNgayNop.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(482, 56);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 18;
            label3.Text = "Ngày nộp";
            // 
            // txtCoQuanNop
            // 
            txtCoQuanNop.Location = new Point(211, 79);
            txtCoQuanNop.Name = "txtCoQuanNop";
            txtCoQuanNop.Size = new Size(254, 27);
            txtCoQuanNop.TabIndex = 17;
            // 
            // lblCoQuan
            // 
            lblCoQuan.AutoSize = true;
            lblCoQuan.Location = new Point(211, 56);
            lblCoQuan.Name = "lblCoQuan";
            lblCoQuan.Size = new Size(94, 20);
            lblCoQuan.TabIndex = 16;
            lblCoQuan.Text = "Cơ quan nộp";
            // 
            // txtTenSC
            // 
            txtTenSC.Location = new Point(211, 26);
            txtTenSC.Name = "txtTenSC";
            txtTenSC.Size = new Size(463, 27);
            txtTenSC.TabIndex = 15;
            // 
            // txtTenSangChe
            // 
            txtTenSangChe.AutoSize = true;
            txtTenSangChe.Location = new Point(211, 3);
            txtTenSangChe.Name = "txtTenSangChe";
            txtTenSangChe.Size = new Size(94, 20);
            txtTenSangChe.TabIndex = 14;
            txtTenSangChe.Text = "Tên sáng chế";
            // 
            // txtSoDon
            // 
            txtSoDon.Location = new Point(10, 79);
            txtSoDon.Name = "txtSoDon";
            txtSoDon.Size = new Size(171, 27);
            txtSoDon.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 56);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 12;
            label2.Text = "Số đơn đăng ký";
            // 
            // txtMaSC
            // 
            txtMaSC.Location = new Point(10, 26);
            txtMaSC.Name = "txtMaSC";
            txtMaSC.Size = new Size(171, 27);
            txtMaSC.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 3);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 10;
            label1.Text = "Mã SC";
            // 
            // pnlTieude
            // 
            pnlTieude.Controls.Add(label4);
            pnlTieude.Dock = DockStyle.Top;
            pnlTieude.Location = new Point(15, 15);
            pnlTieude.Name = "pnlTieude";
            pnlTieude.Size = new Size(1203, 51);
            pnlTieude.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(3, 11);
            label4.Name = "label4";
            label4.Size = new Size(256, 28);
            label4.TabIndex = 0;
            label4.Text = "📄 THÔNG TIN SÁNG CHẾ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(438, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(404, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ SÁNG CHẾ\r\n";
            lblTitle.Click += lblTitle_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 94, 32);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1263, 90);
            panel1.TabIndex = 0;
            // 
            // FrmSangChe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1263, 1153);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmSangChe";
            Text = " ";
            WindowState = FormWindowState.Maximized;
            Load += FrmSangChe_Load;
            panel2.ResumeLayout(false);
            pnlAction.ResumeLayout(false);
            pnlTacGia.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachSangChe).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            pnlTacGiaLeft.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).EndInit();
            pnlThongTin.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlVanBang.ResumeLayout(false);
            pnlVanBang.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            pnlTieude.ResumeLayout(false);
            pnlTieude.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel pnlThongTin;
        private Panel pnlTieude;
        private Panel pnlVanBang;
        private Panel panel3;
        private ComboBox cbTinhTrang;
        private Label label5;
        private DateTimePicker dtNgayNop;
        private Label label3;
        private TextBox txtCoQuanNop;
        private Label lblCoQuan;
        private TextBox txtTenSC;
        private Label txtTenSangChe;
        private TextBox txtSoDon;
        private Label label2;
        private TextBox txtMaSC;
        private Label label1;
        private Label label4;
        private Panel panel4;
        private Label label6;
        private DateTimePicker dtKetThuc;
        private Label label11;
        private DateTimePicker dtBatDau;
        private Label label10;
        private DateTimePicker dtNgayCongBo;
        private Label label9;
        private DateTimePicker dtNgayCap;
        private Label label8;
        private Label label7;
        private TextBox txtSoVanBang;
        private Panel pnlTacGia;
        private Panel pnlAction;
        private Button btnQuaylai;
        private Button btnXoa2;
        private Button btnCapNhat;
        private Button btnHuy;
        private Button btnThem2;
        private Panel panel6;
        private DataGridView dgvDanhSachSangChe;
        private Panel panel7;
        private Label label13;
        private Label label14;
        private ComboBox cbGiangVien;
        private Label label15;
        private TextBox txtVaiTro;
        private DataGridViewTextBoxColumn colMaSC;
        private DataGridViewTextBoxColumn colNgayNop;
        private DataGridViewTextBoxColumn colCoQuan;
        private DataGridViewTextBoxColumn colTenSC;
        private DataGridViewTextBoxColumn colSoDon;
        private DataGridViewTextBoxColumn colTinhTrang;
        private Panel pnlTacGiaLeft;
        private Panel panel5;
        private Button btnThem;
        private Button btnXoa;
        private Label label12;
        private DataGridView dgvTacGia;
        private Label lblTitle;
        private Panel panel1;
        private DataGridViewTextBoxColumn colMaCB;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colVaiTro;
    }
}