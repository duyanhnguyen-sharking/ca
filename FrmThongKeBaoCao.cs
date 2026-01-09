using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.IO;
using OfficeOpenXml.Style;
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
    public partial class FrmThongKeBaoCao : Form
    {
        string connStr =
@"Server=LAPTOP-GSBALD78\SQLEXPRESS;
Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";
        public FrmThongKeBaoCao()
        {
            InitializeComponent();
        }
        DataTable GetTongHopGioNCKH()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
SELECT 
    ChuNhiemDT,
    COUNT(*) AS SoDeTai,
    ISNULL(SUM(TongGioKhoaHoc),0) AS TongGioNCKH
FROM DeTaiNCKH";

            if (cbNam.SelectedIndex > 0)
                sql += " WHERE NamDangKy = @Nam";

            sql += @"
 GROUP BY ChuNhiemDT
 ORDER BY ChuNhiemDT";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            if (cbNam.SelectedIndex > 0)
                da.SelectCommand.Parameters.AddWithValue("@Nam", cbNam.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        private void FrmThongKeBaoCao_Load(object sender, EventArgs e)
        {
            LoadNamDangKy();
            LoadThongKeTong();
            LoadDanhSachDeTai();
        }
        void LoadNamDangKy()
        {
            cbNam.Items.Clear();
            cbNam.Items.Add("Tất cả");

            for (int i = 2020; i <= DateTime.Now.Year; i++)
                cbNam.Items.Add(i);

            cbNam.SelectedIndex = 0;
        }
        void LoadThongKeTong()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
SELECT
    COUNT(*) AS TongDeTai,
    ISNULL(SUM(TongGioKhoaHoc),0) AS TongGio,
    COUNT(DISTINCT ChuNhiemDT) AS TongChuNhiem
FROM DeTaiNCKH";

            // Nếu chọn năm cụ thể thì lọc theo năm
            if (cbNam.SelectedIndex > 0)
                sql += " WHERE NamDangKy = @Nam";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            if (cbNam.SelectedIndex > 0)
                da.SelectCommand.Parameters.AddWithValue("@Nam", cbNam.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                lblTongDeTai.Text = dt.Rows[0]["TongDeTai"].ToString();
                lblTongGio.Text = dt.Rows[0]["TongGio"].ToString();
                lblChuNhiem.Text = dt.Rows[0]["TongChuNhiem"].ToString();
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachDeTai();
            LoadThongKeTong();
        }

        void LoadDanhSachDeTai()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
SELECT
    MaDT,
    TenDeTai,
    DonViChuTri,
    ChuNhiemDT,
    NamDangKy,
    CapNhiemVu,
    ThoiGianThucHien,
    TongGioKhoaHoc
FROM DeTaiNCKH";

            if (cbNam.SelectedIndex > 0)
                sql += " WHERE NamDangKy = @Nam";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            if (cbNam.SelectedIndex > 0)
                da.SelectCommand.Parameters.AddWithValue("@Nam", cbNam.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvThongKe.DataSource = dt;
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cbNam.SelectedIndex = 0;
            LoadThongKeTong();
            LoadDanhSachDeTai();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
           
            if (dgvThongKe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                    sfd.FileName = "ThongKe_NCKH.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    using (var package = new ExcelPackage())
                    {
                        var ws = package.Workbook.Worksheets.Add("BÁO CÁO NCKH");

                        int row = 1;

                        // ===== TIÊU ĐỀ =====
                        ws.Cells[row, 1].Value = "BÁO CÁO THỐNG KÊ NCKH";
                        ws.Cells[row, 1, row, dgvThongKe.Columns.Count].Merge = true;
                        ws.Cells[row, 1].Style.Font.Size = 18;
                        ws.Cells[row, 1].Style.Font.Bold = true;
                        ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        // ===== THÔNG TIN TỔNG QUAN =====
                        row += 2;
                        ws.Cells[row, 1].Value = "Tổng đề tài:";
                        ws.Cells[row, 2].Value = lblTongDeTai.Text;

                        ws.Cells[row + 1, 1].Value = "Tổng giờ NCKH:";
                        ws.Cells[row + 1, 2].Value = lblTongGio.Text;

                        ws.Cells[row + 2, 1].Value = "Năm:";
                        ws.Cells[row + 2, 2].Value = cbNam.Text;

                        ws.Cells[row, 1, row + 2, 1].Style.Font.Bold = true;

                        // ===== BẢNG 1: DANH SÁCH ĐỀ TÀI =====
                        row += 4;
                        ws.Cells[row, 1].Value = "Danh sách đề tài NCKH";
                        ws.Cells[row, 1].Style.Font.Bold = true;
                        row += 2;

                        // Header
                        for (int i = 0; i < dgvThongKe.Columns.Count; i++)
                        {
                            ws.Cells[row, i + 1].Value = dgvThongKe.Columns[i].HeaderText;
                            ws.Cells[row, i + 1].Style.Font.Bold = true;
                            ws.Cells[row, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[row, i + 1].Style.Fill.BackgroundColor
                                .SetColor(System.Drawing.Color.LightBlue);
                            ws.Cells[row, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Data
                        row++;
                        foreach (DataGridViewRow dgvr in dgvThongKe.Rows)
                        {
                            if (dgvr.IsNewRow) continue;

                            for (int i = 0; i < dgvThongKe.Columns.Count; i++)
                            {
                                ws.Cells[row, i + 1].Value = dgvr.Cells[i].Value?.ToString();
                                ws.Cells[row, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            }
                            row++;
                        }

                        // ===== BẢNG 2: TỔNG HỢP GIỜ THEO CHỦ NHIỆM =====
                        DataTable dtTongHop = GetTongHopGioNCKH();

                        row += 2;
                        ws.Cells[row, 1].Value = "Tổng hợp giờ NCKH theo chủ nhiệm đề tài";
                        ws.Cells[row, 1].Style.Font.Bold = true;
                        row += 2;

                        // Header
                        ws.Cells[row, 1].Value = "Chủ nhiệm";
                        ws.Cells[row, 2].Value = "Số đề tài";
                        ws.Cells[row, 3].Value = "Tổng giờ NCKH";

                        for (int col = 1; col <= 3; col++)
                        {
                            ws.Cells[row, col].Style.Font.Bold = true;
                            ws.Cells[row, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[row, col].Style.Fill.BackgroundColor
                                .SetColor(System.Drawing.Color.LightGreen);
                            ws.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Data
                        row++;
                        foreach (DataRow r in dtTongHop.Rows)
                        {
                            ws.Cells[row, 1].Value = r["ChuNhiemDT"].ToString();
                            ws.Cells[row, 2].Value = r["SoDeTai"].ToString();
                            ws.Cells[row, 3].Value = r["TongGioNCKH"].ToString();

                            for (int col = 1; col <= 3; col++)
                                ws.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            row++;
                        }

                        // Autofit
                        ws.Cells.AutoFitColumns();

                        // === LƯU FILE BẰNG SaveAs ===
                        var fi = new FileInfo(sfd.FileName);
                        package.SaveAs(fi);
                    }

                    MessageBox.Show("Xuất báo cáo thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
            }
        }
    }
}