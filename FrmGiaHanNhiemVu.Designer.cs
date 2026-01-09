namespace LoginRegisterWinform
{
    partial class FrmGiaHanNhiemVu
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            label1 = new Label();
            pnlMain = new Panel();
            pnlRight = new Panel();
            grpLichSuGiaHan = new GroupBox();
            dgvLichSuGiaHan = new DataGridView();
            colLanGiaHan = new DataGridViewTextBoxColumn();
            colLyDo = new DataGridViewTextBoxColumn();
            colThoiGianGiaHan = new DataGridViewTextBoxColumn();
            label9 = new Label();
            grpThongTinGiaHan = new GroupBox();
            label8 = new Label();
            panel5 = new Panel();
            dtpGiaHan = new DateTimePicker();
            label7 = new Label();
            panel4 = new Panel();
            txtLyDo = new TextBox();
            label6 = new Label();
            panel3 = new Panel();
            txtLanGiaHan = new TextBox();
            label5 = new Label();
            panel2 = new Panel();
            txtNoiDung = new TextBox();
            label4 = new Label();
            panel1 = new Panel();
            txtMaNhiemVu = new TextBox();
            label3 = new Label();
            pnlLeft = new Panel();
            panel6 = new Panel();
            label2 = new Label();
            dgvNhiemVu = new DataGridView();
            colMaNhiemVu = new DataGridViewTextBoxColumn();
            pnlAction = new Panel();
            btnLamMoi = new Button();
            btnGiaHan = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlRight.SuspendLayout();
            grpLichSuGiaHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuGiaHan).BeginInit();
            grpThongTinGiaHan.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            pnlLeft.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).BeginInit();
            pnlAction.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(27, 94, 32);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1263, 78);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(218, 9);
            label1.Name = "label1";
            label1.Size = new Size(893, 54);
            label1.TabIndex = 0;
            label1.Text = "GIA HẠN NHIỆM VỤ NGHIÊN CỨU KHOA HỌC";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 78);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(10);
            pnlMain.Size = new Size(1263, 997);
            pnlMain.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(grpLichSuGiaHan);
            pnlRight.Controls.Add(grpThongTinGiaHan);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(520, 10);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(10);
            pnlRight.Size = new Size(733, 977);
            pnlRight.TabIndex = 1;
            // 
            // grpLichSuGiaHan
            // 
            grpLichSuGiaHan.Controls.Add(dgvLichSuGiaHan);
            grpLichSuGiaHan.Controls.Add(label9);
            grpLichSuGiaHan.Dock = DockStyle.Fill;
            grpLichSuGiaHan.Location = new Point(10, 624);
            grpLichSuGiaHan.Name = "grpLichSuGiaHan";
            grpLichSuGiaHan.Size = new Size(713, 343);
            grpLichSuGiaHan.TabIndex = 1;
            grpLichSuGiaHan.TabStop = false;
            // 
            // dgvLichSuGiaHan
            // 
            dgvLichSuGiaHan.AllowUserToAddRows = false;
            dgvLichSuGiaHan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSuGiaHan.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvLichSuGiaHan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLichSuGiaHan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuGiaHan.Columns.AddRange(new DataGridViewColumn[] { colLanGiaHan, colLyDo, colThoiGianGiaHan });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvLichSuGiaHan.DefaultCellStyle = dataGridViewCellStyle2;
            dgvLichSuGiaHan.Dock = DockStyle.Fill;
            dgvLichSuGiaHan.Location = new Point(3, 23);
            dgvLichSuGiaHan.Name = "dgvLichSuGiaHan";
            dgvLichSuGiaHan.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLichSuGiaHan.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvLichSuGiaHan.RowHeadersWidth = 51;
            dgvLichSuGiaHan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSuGiaHan.Size = new Size(707, 317);
            dgvLichSuGiaHan.TabIndex = 1;
            // 
            // colLanGiaHan
            // 
            colLanGiaHan.DataPropertyName = "LanGiaHan";
            colLanGiaHan.HeaderText = "Lần gia hạn";
            colLanGiaHan.MinimumWidth = 6;
            colLanGiaHan.Name = "colLanGiaHan";
            colLanGiaHan.ReadOnly = true;
            // 
            // colLyDo
            // 
            colLyDo.DataPropertyName = "LyDo";
            colLyDo.HeaderText = "Lý do";
            colLyDo.MinimumWidth = 6;
            colLyDo.Name = "colLyDo";
            colLyDo.ReadOnly = true;
            // 
            // colThoiGianGiaHan
            // 
            colThoiGianGiaHan.DataPropertyName = "ThoiGianGiaHan";
            colThoiGianGiaHan.HeaderText = "Thời gian gia hạn";
            colThoiGianGiaHan.MinimumWidth = 6;
            colThoiGianGiaHan.Name = "colThoiGianGiaHan";
            colThoiGianGiaHan.ReadOnly = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(113, 0);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 0;
            label9.Text = "Lịch sử gia hạn";
            // 
            // grpThongTinGiaHan
            // 
            grpThongTinGiaHan.Controls.Add(label8);
            grpThongTinGiaHan.Controls.Add(panel5);
            grpThongTinGiaHan.Controls.Add(panel4);
            grpThongTinGiaHan.Controls.Add(panel3);
            grpThongTinGiaHan.Controls.Add(panel2);
            grpThongTinGiaHan.Controls.Add(panel1);
            grpThongTinGiaHan.Dock = DockStyle.Top;
            grpThongTinGiaHan.Location = new Point(10, 10);
            grpThongTinGiaHan.Name = "grpThongTinGiaHan";
            grpThongTinGiaHan.Size = new Size(713, 614);
            grpThongTinGiaHan.TabIndex = 0;
            grpThongTinGiaHan.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(60, 0);
            label8.Name = "label8";
            label8.Size = new Size(212, 31);
            label8.TabIndex = 5;
            label8.Text = "Thông tin nhiệm vụ";
            // 
            // panel5
            // 
            panel5.Controls.Add(dtpGiaHan);
            panel5.Controls.Add(label7);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 494);
            panel5.Name = "panel5";
            panel5.Size = new Size(707, 117);
            panel5.TabIndex = 4;
            // 
            // dtpGiaHan
            // 
            dtpGiaHan.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpGiaHan.Format = DateTimePickerFormat.Short;
            dtpGiaHan.Location = new Point(226, 32);
            dtpGiaHan.Name = "dtpGiaHan";
            dtpGiaHan.Size = new Size(205, 38);
            dtpGiaHan.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(26, 40);
            label7.Name = "label7";
            label7.Size = new Size(178, 28);
            label7.TabIndex = 4;
            label7.Text = "Thời gian gia hạn";
            // 
            // panel4
            // 
            panel4.Controls.Add(txtLyDo);
            panel4.Controls.Add(label6);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(3, 379);
            panel4.Name = "panel4";
            panel4.Size = new Size(707, 115);
            panel4.TabIndex = 3;
            // 
            // txtLyDo
            // 
            txtLyDo.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLyDo.Location = new Point(170, 27);
            txtLyDo.Multiline = true;
            txtLyDo.Name = "txtLyDo";
            txtLyDo.Size = new Size(534, 43);
            txtLyDo.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(26, 32);
            label6.Name = "label6";
            label6.Size = new Size(138, 28);
            label6.TabIndex = 3;
            label6.Text = "Lý do gia hạn";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtLanGiaHan);
            panel3.Controls.Add(label5);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(3, 271);
            panel3.Name = "panel3";
            panel3.Size = new Size(707, 108);
            panel3.TabIndex = 2;
            // 
            // txtLanGiaHan
            // 
            txtLanGiaHan.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLanGiaHan.Location = new Point(153, 28);
            txtLanGiaHan.Name = "txtLanGiaHan";
            txtLanGiaHan.Size = new Size(147, 38);
            txtLanGiaHan.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(26, 33);
            label5.Name = "label5";
            label5.Size = new Size(121, 28);
            label5.TabIndex = 2;
            label5.Text = "Lần gia hạn";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtNoiDung);
            panel2.Controls.Add(label4);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 141);
            panel2.Name = "panel2";
            panel2.Size = new Size(707, 130);
            panel2.TabIndex = 1;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoiDung.Location = new Point(132, 33);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(572, 43);
            txtNoiDung.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(26, 43);
            label4.Name = "label4";
            label4.Size = new Size(100, 28);
            label4.TabIndex = 1;
            label4.Text = "Nội dung";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtMaNhiemVu);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 23);
            panel1.Name = "panel1";
            panel1.Size = new Size(707, 118);
            panel1.TabIndex = 0;
            // 
            // txtMaNhiemVu
            // 
            txtMaNhiemVu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaNhiemVu.Location = new Point(170, 30);
            txtMaNhiemVu.Multiline = true;
            txtMaNhiemVu.Name = "txtMaNhiemVu";
            txtMaNhiemVu.Size = new Size(147, 43);
            txtMaNhiemVu.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(26, 35);
            label3.Name = "label3";
            label3.Size = new Size(136, 28);
            label3.TabIndex = 0;
            label3.Text = "Mã nhiệm vụ";
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(panel6);
            pnlLeft.Controls.Add(dgvNhiemVu);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(10, 10);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(10);
            pnlLeft.Size = new Size(510, 977);
            pnlLeft.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.Controls.Add(label2);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(10, 10);
            panel6.Name = "panel6";
            panel6.Size = new Size(490, 105);
            panel6.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(48, 32);
            label2.Name = "label2";
            label2.Size = new Size(369, 54);
            label2.TabIndex = 0;
            label2.Text = "Nhiệm vụ quá hạn";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // dgvNhiemVu
            // 
            dgvNhiemVu.AllowUserToAddRows = false;
            dgvNhiemVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhiemVu.BackgroundColor = Color.White;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvNhiemVu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvNhiemVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhiemVu.Columns.AddRange(new DataGridViewColumn[] { colMaNhiemVu });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvNhiemVu.DefaultCellStyle = dataGridViewCellStyle5;
            dgvNhiemVu.Dock = DockStyle.Bottom;
            dgvNhiemVu.Location = new Point(10, 121);
            dgvNhiemVu.Name = "dgvNhiemVu";
            dgvNhiemVu.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvNhiemVu.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvNhiemVu.RowHeadersWidth = 51;
            dgvNhiemVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhiemVu.Size = new Size(490, 846);
            dgvNhiemVu.TabIndex = 1;
            dgvNhiemVu.CellClick += dgvNhiemVu_CellClick;
            // 
            // colMaNhiemVu
            // 
            colMaNhiemVu.DataPropertyName = "MaNhiemVu";
            colMaNhiemVu.HeaderText = "Mã nhiệm vụ";
            colMaNhiemVu.MinimumWidth = 6;
            colMaNhiemVu.Name = "colMaNhiemVu";
            colMaNhiemVu.ReadOnly = true;
            // 
            // pnlAction
            // 
            pnlAction.Controls.Add(btnLamMoi);
            pnlAction.Controls.Add(btnGiaHan);
            pnlAction.Dock = DockStyle.Bottom;
            pnlAction.Location = new Point(0, 1075);
            pnlAction.Name = "pnlAction";
            pnlAction.Size = new Size(1263, 78);
            pnlAction.TabIndex = 2;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.SteelBlue;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = SystemColors.Control;
            btnLamMoi.Location = new Point(1111, 18);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(132, 47);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnGiaHan
            // 
            btnGiaHan.BackColor = Color.Green;
            btnGiaHan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGiaHan.ForeColor = SystemColors.Control;
            btnGiaHan.Location = new Point(909, 19);
            btnGiaHan.Name = "btnGiaHan";
            btnGiaHan.Size = new Size(132, 47);
            btnGiaHan.TabIndex = 0;
            btnGiaHan.Text = "Gia hạn";
            btnGiaHan.UseVisualStyleBackColor = false;
            btnGiaHan.Click += btnGiaHan_Click;
            // 
            // FrmGiaHanNhiemVu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1263, 1153);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Controls.Add(pnlAction);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmGiaHanNhiemVu";
            Text = "FrmGiaHanNhiemVu";
            Load += FrmGiaHanNhiemVu_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            grpLichSuGiaHan.ResumeLayout(false);
            grpLichSuGiaHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuGiaHan).EndInit();
            grpThongTinGiaHan.ResumeLayout(false);
            grpThongTinGiaHan.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlLeft.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhiemVu).EndInit();
            pnlAction.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Panel pnlMain;
        private Panel pnlLeft;
        private DataGridView dgvNhiemVu;
        private Label label2;
        private Panel pnlRight;
        private GroupBox grpThongTinGiaHan;
        private TextBox txtNoiDung;
        private TextBox txtLanGiaHan;
        private TextBox txtLyDo;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private DateTimePicker dtpGiaHan;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel1;
        private GroupBox grpLichSuGiaHan;
        private Label label8;
        private DataGridView dgvLichSuGiaHan;
        private Label label9;
        private Panel pnlAction;
        private Button btnLamMoi;
        private Button btnGiaHan;
        private DataGridViewTextBoxColumn colMaNhiemVu;
        private Panel panel6;
        private TextBox txtMaNhiemVu;
        private DataGridViewTextBoxColumn colLanGiaHan;
        private DataGridViewTextBoxColumn colLyDo;
        private DataGridViewTextBoxColumn colThoiGianGiaHan;
    }
}