using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginRegisterWinform
{
    public partial class FrmTrangChu : Form
    {
        private Form currentFormChild;
        public FrmTrangChu()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            // Đóng form cũ nếu có
            if (currentFormChild != null)
                currentFormChild.Close();

            currentFormChild = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel2.Controls.Clear();
            panel2.Controls.Add(childForm);
            panel2.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }


        private void FrmTrangChu_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
        private void lblThoat_Click(object sender, EventArgs e)
        {
            FrmChaoMung frm = new FrmChaoMung();
            frm.Show();
            this.Hide();

        }

        private void FrmTrangChu_Load(object sender, EventArgs e)
        {
            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
            HienTrangChuTrongPanel();
        }
        private void lblQuanLyCanBo_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmGiangVien());
        }

        private void lblGiaoTrinhTaiLieu_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmGiaoTrinh());
        }

        private void lblCongBoKhoaHoc_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmCongBoKhoaHoc());
        }

        private void lblSangCheVanBang_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmSangChe());
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new DeTaiNCKH());
        }

        private void lblThongKeBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmThongKeBaoCao());
        }

        private void lblGiaHanNhiemVu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmGiaHanNhiemVu());
        }

        private void lblHoidongdanhgia_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmHoiDongDanhGia());
        }

        private void lblNhiemVu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmKeHoachNCKH());
        }

        private void btnTongHopGio_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmTongHopGioNCKH());
        }

        private void lblTrangChu_Click(object sender, EventArgs e)
        {
            HienTrangChuTrongPanel();
        }
        private void HienTrangChuTrongPanel()
        {
            // Nếu trước đó có form con thì đóng lại
            if (currentFormChild != null)
            {
                currentFormChild.Close();
                currentFormChild = null;
            }

            panel2.Controls.Clear();
            panel2.BackColor = Color.FromArgb(245, 248, 252); // nền xám nhạt

            var tblMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(15),
                BackColor = panel2.BackColor
            };

            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); // trái
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40)); // phải
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 55));       // hàng trên
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 45));       // hàng dưới

            // ============ A. THỐNG KÊ NHANH (TRÁI, HÀNG TRÊN) ============
            var grpStats = new GroupBox
            {
                Text = "Thống kê nhanh",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White
            };

            var tblStats = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(10)
            };
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 34));

            tblStats.Controls.Add(CreateStatCard("📄  Công bố khoa học", "6"), 0, 0);
            tblStats.Controls.Add(CreateStatCard("📘  Giáo trình – tài liệu", "4"), 1, 0);
            tblStats.Controls.Add(CreateStatCard("💡  Sáng chế – văn bằng", "7"), 0, 1);
            tblStats.Controls.Add(CreateStatCard("🧪  Đề tài nghiên cứu", "10"), 1, 1);

            var pnlTotal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(230, 238, 252),
                Margin = new Padding(5),
            };

            var lblTotalTitle = new Label
            {
                Text = "Tổng giờ NCKH năm nay",
                Dock = DockStyle.Left,
                Width = 220,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(40, 70, 120),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblTotalValue = new Label
            {
                Text = "3000 giờ",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 80, 160),
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlTotal.Controls.Add(lblTotalValue);
            pnlTotal.Controls.Add(lblTotalTitle);
            tblStats.Controls.Add(pnlTotal, 0, 2);
            tblStats.SetColumnSpan(pnlTotal, 2);

            grpStats.Controls.Add(tblStats);
            tblMain.Controls.Add(grpStats, 0, 0);

            // ============ B. NHIỆM VỤ SẮP ĐẾN HẠN (PHẢI, HÀNG TRÊN) ============
            var grpTasks = new GroupBox
            {
                Text = "Nhiệm vụ sắp đến hạn",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White
            };

            var dgvTasks = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            dgvTasks.Columns.Add("colTen", "Nhiệm vụ");
            dgvTasks.Columns.Add("colHan", "Hạn");

            dgvTasks.Rows.Add("Nộp công bố quốc tế", "31/03/2026");
            dgvTasks.Rows.Add("Nộp giáo trình quý I", "07/04/2026");
            dgvTasks.Rows.Add("Dự họp hội đồng đánh giá", "15/04/2026");

            grpTasks.Controls.Add(dgvTasks);
            tblMain.Controls.Add(grpTasks, 1, 0);

            // ============ C. THÔNG BÁO – TIN TỨC (TRÁI, HÀNG DƯỚI) ============
            var grpNews = new GroupBox
            {
                Text = "Thông báo – tin tức",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White
            };

            var lstNews = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None
            };

            lstNews.Items.Add("📢  Kế hoạch NCKH năm 2026 đã ban hành.");
            lstNews.Items.Add("📌  Hạn chót nộp công bố quốc tế: 31/03/2026.");
            lstNews.Items.Add("🎓  Hội nghị khoa học cấp Học viện ngày 15/04/2026.");

            grpNews.Controls.Add(lstNews);
            tblMain.Controls.Add(grpNews, 0, 1);

            // ============ D. THAO TÁC NHANH (PHẢI, HÀNG DƯỚI) ============
            var grpQuick = new GroupBox
            {
                Text = "Thao tác nhanh",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White
            };

            var flpQuick = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10),
                AutoScroll = true
            };

            flpQuick.Controls.Add(CreateActionButton("➕  Thêm công bố mới"));
            flpQuick.Controls.Add(CreateActionButton("➕  Thêm đề tài NCKH"));
            flpQuick.Controls.Add(CreateActionButton("➕  Thêm sáng chế – văn bằng"));
            flpQuick.Controls.Add(CreateActionButton("📊  Xuất báo cáo NCKH"));
            flpQuick.Controls.Add(CreateActionButton("📘  Xem hướng dẫn sử dụng"));

            grpQuick.Controls.Add(flpQuick);
            tblMain.Controls.Add(grpQuick, 1, 1);

            // THÊM VÀO PANEL PHẢI
            panel2.Controls.Add(tblMain);
        }

        // Ô thống kê
        private Panel CreateStatCard(string title, string value)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(230, 238, 252),
                Margin = new Padding(5),
            };

            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(40, 70, 120),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblValue = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 80, 160),
                TextAlign = ContentAlignment.MiddleRight
            };

            pnl.Controls.Add(lblValue);
            pnl.Controls.Add(lblTitle);
            return pnl;
        }

        // Nút thao tác nhanh
        private Button CreateActionButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Width = 260,
                Height = 42,
                Margin = new Padding(3),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
            };

            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 230);
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }

    }
}
