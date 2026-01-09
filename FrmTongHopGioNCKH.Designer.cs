namespace LoginRegisterWinform
{
    partial class FrmTongHopGioNCKH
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
            panel2 = new Panel();
            lblTongGio = new Label();
            lblTongGioLabel = new Label();
            pnlSoGV = new Panel();
            lblSoGV = new Label();
            lblSoGVLabel = new Label();
            panel3 = new Panel();
            pnlBottom = new Panel();
            btnXuat = new Button();
            panel4 = new Panel();
            white = new DataGridView();
            colMaCB = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colGioDeTai = new DataGridViewTextBoxColumn();
            colGioGiaoTrinh = new DataGridViewTextBoxColumn();
            colGioCongBo = new DataGridViewTextBoxColumn();
            colTongGioNCKH = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlSoGV.SuspendLayout();
            panel3.SuspendLayout();
            pnlBottom.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)white).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(27, 94, 32);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1263, 125);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(406, 35);
            label1.Name = "label1";
            label1.Size = new Size(442, 54);
            label1.TabIndex = 0;
            label1.Text = "TỔNG HỢP GIỜ NCKH";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pnlSoGV);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 125);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(20);
            panel1.Size = new Size(1263, 255);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblTongGio);
            panel2.Controls.Add(lblTongGioLabel);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(632, 20);
            panel2.Name = "panel2";
            panel2.Size = new Size(608, 215);
            panel2.TabIndex = 1;
            // 
            // lblTongGio
            // 
            lblTongGio.AutoSize = true;
            lblTongGio.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongGio.ForeColor = Color.RoyalBlue;
            lblTongGio.Location = new Point(269, 106);
            lblTongGio.Name = "lblTongGio";
            lblTongGio.Size = new Size(148, 46);
            lblTongGio.TabIndex = 1;
            lblTongGio.Text = "tổng giờ";
            lblTongGio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTongGioLabel
            // 
            lblTongGioLabel.AutoSize = true;
            lblTongGioLabel.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongGioLabel.Location = new Point(187, 20);
            lblTongGioLabel.Name = "lblTongGioLabel";
            lblTongGioLabel.Size = new Size(278, 46);
            lblTongGioLabel.TabIndex = 0;
            lblTongGioLabel.Text = "TỔNG GIỜ NCKH";
            // 
            // pnlSoGV
            // 
            pnlSoGV.BackColor = Color.WhiteSmoke;
            pnlSoGV.BorderStyle = BorderStyle.FixedSingle;
            pnlSoGV.Controls.Add(lblSoGV);
            pnlSoGV.Controls.Add(lblSoGVLabel);
            pnlSoGV.Dock = DockStyle.Left;
            pnlSoGV.Location = new Point(20, 20);
            pnlSoGV.Name = "pnlSoGV";
            pnlSoGV.Size = new Size(612, 215);
            pnlSoGV.TabIndex = 0;
            // 
            // lblSoGV
            // 
            lblSoGV.AutoSize = true;
            lblSoGV.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoGV.ForeColor = Color.OrangeRed;
            lblSoGV.Location = new Point(224, 106);
            lblSoGV.Name = "lblSoGV";
            lblSoGV.Size = new Size(106, 46);
            lblSoGV.TabIndex = 1;
            lblSoGV.Text = "giá trị";
            lblSoGV.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSoGVLabel
            // 
            lblSoGVLabel.AutoSize = true;
            lblSoGVLabel.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoGVLabel.Location = new Point(165, 20);
            lblSoGVLabel.Name = "lblSoGVLabel";
            lblSoGVLabel.Size = new Size(256, 46);
            lblSoGVLabel.TabIndex = 0;
            lblSoGVLabel.Text = "SỐ GIẢNG VIÊN";
            // 
            // panel3
            // 
            panel3.Controls.Add(pnlBottom);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(panel1);
            panel3.Controls.Add(pnlHeader);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1263, 1153);
            panel3.TabIndex = 2;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.WhiteSmoke;
            pnlBottom.Controls.Add(btnXuat);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 1028);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1263, 125);
            pnlBottom.TabIndex = 3;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(526, 39);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(144, 50);
            btnXuat.TabIndex = 0;
            btnXuat.Text = "Xuất Excel";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(white);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 380);
            panel4.Name = "panel4";
            panel4.Size = new Size(1263, 618);
            panel4.TabIndex = 2;
            // 
            // white
            // 
            white.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            white.BackgroundColor = Color.White;
            white.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            white.Columns.AddRange(new DataGridViewColumn[] { colMaCB, colHoTen, colGioDeTai, colGioGiaoTrinh, colGioCongBo, colTongGioNCKH });
            white.Dock = DockStyle.Fill;
            white.Location = new Point(0, 0);
            white.Name = "white";
            white.RowHeadersWidth = 51;
            white.Size = new Size(1263, 618);
            white.TabIndex = 0;
            // 
            // colMaCB
            // 
            colMaCB.DataPropertyName = "MaCB";
            colMaCB.HeaderText = "Mã cán bộ";
            colMaCB.MinimumWidth = 6;
            colMaCB.Name = "colMaCB";
            colMaCB.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colGioDeTai
            // 
            colGioDeTai.DataPropertyName = "GioDeTai";
            colGioDeTai.HeaderText = "Giờ đề tài";
            colGioDeTai.MinimumWidth = 6;
            colGioDeTai.Name = "colGioDeTai";
            colGioDeTai.ReadOnly = true;
            // 
            // colGioGiaoTrinh
            // 
            colGioGiaoTrinh.DataPropertyName = "GioGiaoTrinh";
            colGioGiaoTrinh.HeaderText = "Giờ giáo trình";
            colGioGiaoTrinh.MinimumWidth = 6;
            colGioGiaoTrinh.Name = "colGioGiaoTrinh";
            colGioGiaoTrinh.ReadOnly = true;
            // 
            // colGioCongBo
            // 
            colGioCongBo.DataPropertyName = "GioCongBo";
            colGioCongBo.HeaderText = "Giờ công bố";
            colGioCongBo.MinimumWidth = 6;
            colGioCongBo.Name = "colGioCongBo";
            colGioCongBo.ReadOnly = true;
            // 
            // colTongGioNCKH
            // 
            colTongGioNCKH.DataPropertyName = "TongGioNCKH";
            colTongGioNCKH.HeaderText = "Tổng giờ khoa học";
            colTongGioNCKH.MinimumWidth = 6;
            colTongGioNCKH.Name = "colTongGioNCKH";
            colTongGioNCKH.ReadOnly = true;
            // 
            // FrmTongHopGioNCKH
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1263, 1153);
            Controls.Add(panel3);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmTongHopGioNCKH";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TongHopGioKhoaHoc";
            WindowState = FormWindowState.Maximized;
            Load += FrmTongHopGioNCKH_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlSoGV.ResumeLayout(false);
            pnlSoGV.PerformLayout();
            panel3.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)white).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Panel panel1;
        private Panel pnlSoGV;
        private Label lblSoGV;
        private Label lblSoGVLabel;
        private Panel panel2;
        private Label lblTongGio;
        private Label lblTongGioLabel;
        private Panel panel3;
        private Panel pnlBottom;
        private Button btnXuat;
        private Panel panel4;
        private DataGridView white;
        private DataGridViewTextBoxColumn colMaCB;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colGioDeTai;
        private DataGridViewTextBoxColumn colGioGiaoTrinh;
        private DataGridViewTextBoxColumn colGioCongBo;
        private DataGridViewTextBoxColumn colTongGioNCKH;
    }
}