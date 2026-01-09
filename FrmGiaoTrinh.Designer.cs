namespace LoginRegisterWinform
{
    partial class FrmGiaoTrinh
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
            label1 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            tabGiaoTrinh = new TabControl();
            tabThongTinGT = new TabPage();
            btnHuy = new Button();
            txtTongGio = new NumericUpDown();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cbCapDo = new ComboBox();
            txtKeywords = new TextBox();
            txtChuyenNganh = new TextBox();
            txtTenGT = new TextBox();
            txtMaGT = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tabTacGia = new TabPage();
            numTyLe = new NumericUpDown();
            txtVaiTro = new TextBox();
            cbGiangVien = new ComboBox();
            btnThemTacGia = new Button();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            tabPage3 = new TabPage();
            btnLuuTienDo = new Button();
            groupBox1 = new GroupBox();
            chkInAn = new CheckBox();
            chkSuaND = new CheckBox();
            chkGopY = new CheckBox();
            chkThamDinh = new CheckBox();
            chkBienSoan = new CheckBox();
            chkGiaoNV = new CheckBox();
            panel1 = new Panel();
            pnlMain = new Panel();
            dgvGiaoTrinh = new DataGridView();
            colMaGT = new DataGridViewTextBoxColumn();
            colTenGT = new DataGridViewTextBoxColumn();
            colChuyenNganh = new DataGridViewTextBoxColumn();
            colCapDaoTao = new DataGridViewTextBoxColumn();
            colKeywords = new DataGridViewTextBoxColumn();
            colTongGio = new DataGridViewTextBoxColumn();
            colGiangVien = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            colDongGop = new DataGridViewTextBoxColumn();
            colGiaoNV = new DataGridViewTextBoxColumn();
            colBienSoan = new DataGridViewTextBoxColumn();
            colThamDinh = new DataGridViewTextBoxColumn();
            colGopY = new DataGridViewTextBoxColumn();
            colSuaND = new DataGridViewTextBoxColumn();
            colInAn = new DataGridViewTextBoxColumn();
            tabGiaoTrinh.SuspendLayout();
            tabThongTinGT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtTongGio).BeginInit();
            tabTacGia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTyLe).BeginInit();
            tabPage3.SuspendLayout();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoTrinh).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(318, 30);
            label1.Name = "label1";
            label1.Size = new Size(435, 38);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ GIÁO TRÌNH & TÀI LIỆU";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // tabGiaoTrinh
            // 
            tabGiaoTrinh.Controls.Add(tabThongTinGT);
            tabGiaoTrinh.Controls.Add(tabTacGia);
            tabGiaoTrinh.Controls.Add(tabPage3);
            tabGiaoTrinh.Dock = DockStyle.Bottom;
            tabGiaoTrinh.Location = new Point(0, 385);
            tabGiaoTrinh.Name = "tabGiaoTrinh";
            tabGiaoTrinh.SelectedIndex = 0;
            tabGiaoTrinh.Size = new Size(1063, 380);
            tabGiaoTrinh.TabIndex = 3;
            tabGiaoTrinh.SelectedIndexChanged += tabGiaoTrinh_SelectedIndexChanged;
            // 
            // tabThongTinGT
            // 
            tabThongTinGT.Controls.Add(btnHuy);
            tabThongTinGT.Controls.Add(txtTongGio);
            tabThongTinGT.Controls.Add(btnXoa);
            tabThongTinGT.Controls.Add(btnSua);
            tabThongTinGT.Controls.Add(btnThem);
            tabThongTinGT.Controls.Add(cbCapDo);
            tabThongTinGT.Controls.Add(txtKeywords);
            tabThongTinGT.Controls.Add(txtChuyenNganh);
            tabThongTinGT.Controls.Add(txtTenGT);
            tabThongTinGT.Controls.Add(txtMaGT);
            tabThongTinGT.Controls.Add(label7);
            tabThongTinGT.Controls.Add(label6);
            tabThongTinGT.Controls.Add(label5);
            tabThongTinGT.Controls.Add(label4);
            tabThongTinGT.Controls.Add(label3);
            tabThongTinGT.Controls.Add(label2);
            tabThongTinGT.Location = new Point(4, 29);
            tabThongTinGT.Name = "tabThongTinGT";
            tabThongTinGT.Padding = new Padding(3);
            tabThongTinGT.Size = new Size(1055, 347);
            tabThongTinGT.TabIndex = 0;
            tabThongTinGT.Text = "Thông tin giáo trình";
            tabThongTinGT.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(581, 287);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(131, 51);
            btnHuy.TabIndex = 17;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click_1;
            // 
            // txtTongGio
            // 
            txtTongGio.Location = new Point(170, 238);
            txtTongGio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            txtTongGio.Name = "txtTongGio";
            txtTongGio.Size = new Size(268, 27);
            txtTongGio.TabIndex = 16;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(390, 287);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(131, 51);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(210, 287);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(131, 51);
            btnSua.TabIndex = 14;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(35, 287);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(131, 51);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cbCapDo
            // 
            cbCapDo.FormattingEnabled = true;
            cbCapDo.Location = new Point(170, 146);
            cbCapDo.Name = "cbCapDo";
            cbCapDo.Size = new Size(268, 28);
            cbCapDo.TabIndex = 12;
            // 
            // txtKeywords
            // 
            txtKeywords.Location = new Point(170, 193);
            txtKeywords.Name = "txtKeywords";
            txtKeywords.Size = new Size(268, 27);
            txtKeywords.TabIndex = 10;
            // 
            // txtChuyenNganh
            // 
            txtChuyenNganh.Location = new Point(170, 99);
            txtChuyenNganh.Name = "txtChuyenNganh";
            txtChuyenNganh.Size = new Size(268, 27);
            txtChuyenNganh.TabIndex = 8;
            // 
            // txtTenGT
            // 
            txtTenGT.Location = new Point(170, 54);
            txtTenGT.Name = "txtTenGT";
            txtTenGT.Size = new Size(268, 27);
            txtTenGT.TabIndex = 7;
            // 
            // txtMaGT
            // 
            txtMaGT.Location = new Point(170, 12);
            txtMaGT.Name = "txtMaGT";
            txtMaGT.Size = new Size(268, 27);
            txtMaGT.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(22, 238);
            label7.Name = "label7";
            label7.Size = new Size(114, 23);
            label7.TabIndex = 5;
            label7.Text = "Tổng giờ KH: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(24, 193);
            label6.Name = "label6";
            label6.Size = new Size(86, 23);
            label6.TabIndex = 4;
            label6.Text = "Keywords:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(22, 146);
            label5.Name = "label5";
            label5.Size = new Size(108, 23);
            label5.TabIndex = 3;
            label5.Text = "Cấp đào tạo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(20, 99);
            label4.Name = "label4";
            label4.Size = new Size(131, 23);
            label4.TabIndex = 2;
            label4.Text = "Chuyên ngành: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(20, 54);
            label3.Name = "label3";
            label3.Size = new Size(119, 23);
            label3.TabIndex = 1;
            label3.Text = "Tên giáo trình:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 12);
            label2.Name = "label2";
            label2.Size = new Size(117, 23);
            label2.TabIndex = 0;
            label2.Text = "Mã giáo trình:";
            // 
            // tabTacGia
            // 
            tabTacGia.Controls.Add(numTyLe);
            tabTacGia.Controls.Add(txtVaiTro);
            tabTacGia.Controls.Add(cbGiangVien);
            tabTacGia.Controls.Add(btnThemTacGia);
            tabTacGia.Controls.Add(label10);
            tabTacGia.Controls.Add(label9);
            tabTacGia.Controls.Add(label8);
            tabTacGia.Location = new Point(4, 29);
            tabTacGia.Name = "tabTacGia";
            tabTacGia.Padding = new Padding(3);
            tabTacGia.Size = new Size(1055, 347);
            tabTacGia.TabIndex = 1;
            tabTacGia.Text = "Tác giả";
            tabTacGia.UseVisualStyleBackColor = true;
            // 
            // numTyLe
            // 
            numTyLe.Location = new Point(147, 128);
            numTyLe.Name = "numTyLe";
            numTyLe.Size = new Size(265, 27);
            numTyLe.TabIndex = 7;
            // 
            // txtVaiTro
            // 
            txtVaiTro.Location = new Point(147, 80);
            txtVaiTro.Name = "txtVaiTro";
            txtVaiTro.Size = new Size(265, 27);
            txtVaiTro.TabIndex = 6;
            // 
            // cbGiangVien
            // 
            cbGiangVien.FormattingEnabled = true;
            cbGiangVien.Location = new Point(147, 33);
            cbGiangVien.Name = "cbGiangVien";
            cbGiangVien.Size = new Size(265, 28);
            cbGiangVien.TabIndex = 5;
            // 
            // btnThemTacGia
            // 
            btnThemTacGia.Location = new Point(30, 171);
            btnThemTacGia.Name = "btnThemTacGia";
            btnThemTacGia.Size = new Size(213, 59);
            btnThemTacGia.TabIndex = 3;
            btnThemTacGia.Text = "Thêm tác giả";
            btnThemTacGia.UseVisualStyleBackColor = true;
            btnThemTacGia.Click += btnThemTacGia_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(30, 132);
            label10.Name = "label10";
            label10.Size = new Size(113, 23);
            label10.TabIndex = 2;
            label10.Text = "% đóng góp: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(30, 84);
            label9.Name = "label9";
            label9.Size = new Size(69, 23);
            label9.TabIndex = 1;
            label9.Text = "Vai trò: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(30, 33);
            label8.Name = "label8";
            label8.Size = new Size(95, 23);
            label8.TabIndex = 0;
            label8.Text = "Giảng viên:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(btnLuuTienDo);
            tabPage3.Controls.Add(groupBox1);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1055, 347);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Tiến độ giáo trình";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnLuuTienDo
            // 
            btnLuuTienDo.Location = new Point(44, 272);
            btnLuuTienDo.Name = "btnLuuTienDo";
            btnLuuTienDo.Size = new Size(208, 45);
            btnLuuTienDo.TabIndex = 1;
            btnLuuTienDo.Text = "Lưu tiến độ";
            btnLuuTienDo.UseVisualStyleBackColor = true;
            btnLuuTienDo.Click += btnLuuTienDo_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkInAn);
            groupBox1.Controls.Add(chkSuaND);
            groupBox1.Controls.Add(chkGopY);
            groupBox1.Controls.Add(chkThamDinh);
            groupBox1.Controls.Add(chkBienSoan);
            groupBox1.Controls.Add(chkGiaoNV);
            groupBox1.Location = new Point(8, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(538, 254);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // chkInAn
            // 
            chkInAn.AutoSize = true;
            chkInAn.Font = new Font("Segoe UI", 10F);
            chkInAn.Location = new Point(26, 204);
            chkInAn.Name = "chkInAn";
            chkInAn.Size = new Size(169, 27);
            chkInAn.TabIndex = 5;
            chkInAn.Text = "In ấn – phát hành";
            chkInAn.UseVisualStyleBackColor = true;
            // 
            // chkSuaND
            // 
            chkSuaND.AutoSize = true;
            chkSuaND.Font = new Font("Segoe UI", 10F);
            chkSuaND.Location = new Point(26, 171);
            chkSuaND.Name = "chkSuaND";
            chkSuaND.Size = new Size(218, 27);
            chkSuaND.TabIndex = 4;
            chkSuaND.Text = "Sửa nội dung thẩm định";
            chkSuaND.UseVisualStyleBackColor = true;
            // 
            // chkGopY
            // 
            chkGopY.AutoSize = true;
            chkGopY.Font = new Font("Segoe UI", 10F);
            chkGopY.Location = new Point(26, 138);
            chkGopY.Name = "chkGopY";
            chkGopY.Size = new Size(159, 27);
            chkGopY.TabIndex = 3;
            chkGopY.Text = "Góp ý phản biện";
            chkGopY.UseVisualStyleBackColor = true;
            // 
            // chkThamDinh
            // 
            chkThamDinh.AutoSize = true;
            chkThamDinh.Font = new Font("Segoe UI", 10F);
            chkThamDinh.Location = new Point(26, 105);
            chkThamDinh.Name = "chkThamDinh";
            chkThamDinh.Size = new Size(188, 27);
            chkThamDinh.TabIndex = 2;
            chkThamDinh.Text = "Thẩm định nội dung";
            chkThamDinh.UseVisualStyleBackColor = true;
            // 
            // chkBienSoan
            // 
            chkBienSoan.AutoSize = true;
            chkBienSoan.Font = new Font("Segoe UI", 10F);
            chkBienSoan.Location = new Point(26, 72);
            chkBienSoan.Name = "chkBienSoan";
            chkBienSoan.Size = new Size(180, 27);
            chkBienSoan.TabIndex = 1;
            chkBienSoan.Text = "Biên soạn nội dung";
            chkBienSoan.UseVisualStyleBackColor = true;
            // 
            // chkGiaoNV
            // 
            chkGiaoNV.AutoSize = true;
            chkGiaoNV.Font = new Font("Segoe UI", 10F);
            chkGiaoNV.Location = new Point(26, 42);
            chkGiaoNV.Name = "chkGiaoNV";
            chkGiaoNV.Size = new Size(143, 27);
            chkGiaoNV.TabIndex = 0;
            chkGiaoNV.Text = "Giao nhiệm vụ";
            chkGiaoNV.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 94, 32);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1063, 90);
            panel1.TabIndex = 5;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(dgvGiaoTrinh);
            pnlMain.Controls.Add(tabGiaoTrinh);
            pnlMain.Controls.Add(panel1);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1063, 765);
            pnlMain.TabIndex = 6;
            // 
            // dgvGiaoTrinh
            // 
            dgvGiaoTrinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoTrinh.BackgroundColor = Color.White;
            dgvGiaoTrinh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoTrinh.Columns.AddRange(new DataGridViewColumn[] { colMaGT, colTenGT, colChuyenNganh, colCapDaoTao, colKeywords, colTongGio, colGiangVien, colVaiTro, colDongGop, colGiaoNV, colBienSoan, colThamDinh, colGopY, colSuaND, colInAn });
            dgvGiaoTrinh.Dock = DockStyle.Fill;
            dgvGiaoTrinh.Location = new Point(0, 90);
            dgvGiaoTrinh.MultiSelect = false;
            dgvGiaoTrinh.Name = "dgvGiaoTrinh";
            dgvGiaoTrinh.ReadOnly = true;
            dgvGiaoTrinh.RowHeadersWidth = 51;
            dgvGiaoTrinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoTrinh.Size = new Size(1063, 295);
            dgvGiaoTrinh.TabIndex = 6;
            dgvGiaoTrinh.CellClick += dgvGiaoTrinh_CellClick;
            // 
            // colMaGT
            // 
            colMaGT.DataPropertyName = "MaGTrinh";
            colMaGT.HeaderText = "Mã giáo trình";
            colMaGT.MinimumWidth = 6;
            colMaGT.Name = "colMaGT";
            colMaGT.ReadOnly = true;
            // 
            // colTenGT
            // 
            colTenGT.DataPropertyName = "TenGTrinh";
            colTenGT.HeaderText = "Tên giáo trình";
            colTenGT.MinimumWidth = 6;
            colTenGT.Name = "colTenGT";
            colTenGT.ReadOnly = true;
            // 
            // colChuyenNganh
            // 
            colChuyenNganh.DataPropertyName = "ChuyenNganh";
            colChuyenNganh.HeaderText = "Chuyên ngành";
            colChuyenNganh.MinimumWidth = 6;
            colChuyenNganh.Name = "colChuyenNganh";
            colChuyenNganh.ReadOnly = true;
            // 
            // colCapDaoTao
            // 
            colCapDaoTao.DataPropertyName = "CapDoDaoTao";
            colCapDaoTao.HeaderText = "Cấp đào tạo";
            colCapDaoTao.MinimumWidth = 6;
            colCapDaoTao.Name = "colCapDaoTao";
            colCapDaoTao.ReadOnly = true;
            // 
            // colKeywords
            // 
            colKeywords.DataPropertyName = "Keywords";
            colKeywords.HeaderText = "Keywords";
            colKeywords.MinimumWidth = 6;
            colKeywords.Name = "colKeywords";
            colKeywords.ReadOnly = true;
            // 
            // colTongGio
            // 
            colTongGio.DataPropertyName = "TongGioKhoaHoc";
            colTongGio.HeaderText = "Tổng giờ khoa học";
            colTongGio.MinimumWidth = 6;
            colTongGio.Name = "colTongGio";
            colTongGio.ReadOnly = true;
            // 
            // colGiangVien
            // 
            colGiangVien.DataPropertyName = "MaCB";
            colGiangVien.HeaderText = "Giảng viên";
            colGiangVien.MinimumWidth = 6;
            colGiangVien.Name = "colGiangVien";
            colGiangVien.ReadOnly = true;
            // 
            // colVaiTro
            // 
            colVaiTro.DataPropertyName = "VaiTro";
            colVaiTro.HeaderText = "Vai trò";
            colVaiTro.MinimumWidth = 6;
            colVaiTro.Name = "colVaiTro";
            colVaiTro.ReadOnly = true;
            // 
            // colDongGop
            // 
            colDongGop.DataPropertyName = "TyLeDongGop";
            colDongGop.HeaderText = "Tỷ lệ đóng góp";
            colDongGop.MinimumWidth = 6;
            colDongGop.Name = "colDongGop";
            colDongGop.ReadOnly = true;
            // 
            // colGiaoNV
            // 
            colGiaoNV.DataPropertyName = "GiaoNhiemVu";
            colGiaoNV.HeaderText = "Giao nhiệm vụ";
            colGiaoNV.MinimumWidth = 6;
            colGiaoNV.Name = "colGiaoNV";
            colGiaoNV.ReadOnly = true;
            // 
            // colBienSoan
            // 
            colBienSoan.DataPropertyName = "BienSoanNoiDung";
            colBienSoan.HeaderText = "Biên soạn nội dung";
            colBienSoan.MinimumWidth = 6;
            colBienSoan.Name = "colBienSoan";
            colBienSoan.ReadOnly = true;
            // 
            // colThamDinh
            // 
            colThamDinh.DataPropertyName = "ThamDinhNoiDung";
            colThamDinh.HeaderText = "Thẩm định nội ";
            colThamDinh.MinimumWidth = 6;
            colThamDinh.Name = "colThamDinh";
            colThamDinh.ReadOnly = true;
            // 
            // colGopY
            // 
            colGopY.DataPropertyName = "GopYPhanBien";
            colGopY.HeaderText = "Góp ý phản biện";
            colGopY.MinimumWidth = 6;
            colGopY.Name = "colGopY";
            colGopY.ReadOnly = true;
            // 
            // colSuaND
            // 
            colSuaND.DataPropertyName = "SuaNoiDungThamDinh";
            colSuaND.HeaderText = "Sửa nội dung thẩm định";
            colSuaND.MinimumWidth = 6;
            colSuaND.Name = "colSuaND";
            colSuaND.ReadOnly = true;
            // 
            // colInAn
            // 
            colInAn.DataPropertyName = "InAnPhatHanh";
            colInAn.HeaderText = "In ấn phát hành";
            colInAn.MinimumWidth = 6;
            colInAn.Name = "colInAn";
            colInAn.ReadOnly = true;
            // 
            // FrmGiaoTrinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1063, 765);
            Controls.Add(pnlMain);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmGiaoTrinh";
            Text = "FrmGiaoTrinh";
            WindowState = FormWindowState.Maximized;
            Load += FrmGiaoTrinh_Load;
            tabGiaoTrinh.ResumeLayout(false);
            tabThongTinGT.ResumeLayout(false);
            tabThongTinGT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtTongGio).EndInit();
            tabTacGia.ResumeLayout(false);
            tabTacGia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTyLe).EndInit();
            tabPage3.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGiaoTrinh).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private TabControl tabGiaoTrinh;
        private TabPage tabThongTinGT;
        private TabPage tabTacGia;
        private TabPage tabPage3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cbCapDo;
        private TextBox txtKeywords;
        private TextBox txtChuyenNganh;
        private TextBox txtTenGT;
        private TextBox txtMaGT;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private NumericUpDown numTyLe;
        private TextBox txtVaiTro;
        private ComboBox cbGiangVien;
        private Button btnThemTacGia;
        private Label label10;
        private Label label9;
        private Label label8;
        private Button btnLuuTienDo;
        private GroupBox groupBox1;
        private CheckBox chkInAn;
        private CheckBox chkSuaND;
        private CheckBox chkGopY;
        private CheckBox chkThamDinh;
        private CheckBox chkBienSoan;
        private CheckBox chkGiaoNV;
        private Panel panel1;
        private Panel pnlMain;
        private DataGridView dgvGiaoTrinh;
        private NumericUpDown txtTongGio;
        private Button btnHuy;
        private DataGridViewTextBoxColumn colMaGT;
        private DataGridViewTextBoxColumn colTenGT;
        private DataGridViewTextBoxColumn colChuyenNganh;
        private DataGridViewTextBoxColumn colCapDaoTao;
        private DataGridViewTextBoxColumn colKeywords;
        private DataGridViewTextBoxColumn colTongGio;
        private DataGridViewTextBoxColumn colGiangVien;
        private DataGridViewTextBoxColumn colVaiTro;
        private DataGridViewTextBoxColumn colDongGop;
        private DataGridViewTextBoxColumn colGiaoNV;
        private DataGridViewTextBoxColumn colBienSoan;
        private DataGridViewTextBoxColumn colThamDinh;
        private DataGridViewTextBoxColumn colGopY;
        private DataGridViewTextBoxColumn colSuaND;
        private DataGridViewTextBoxColumn colInAn;
    }
}