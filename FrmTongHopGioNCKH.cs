using Microsoft.Data.SqlClient;
using OfficeOpenXml;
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
using System.IO;        // thêm dòng này


namespace LoginRegisterWinform
{
    public partial class FrmTongHopGioNCKH : Form
    {
        string connStr =
@"Server=LAPTOP-GSBALD78\SQLEXPRESS;
Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";

        DataTable dtTongHop = new DataTable();
        public FrmTongHopGioNCKH()
        {
            InitializeComponent();
        }

        private void FrmTongHopGioNCKH_Load(object sender, EventArgs e)
        {
            // Không tự sinh cột, dùng cột đã thiết kế
            white.AutoGenerateColumns = false;
            white.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            white.ReadOnly = true;
            white.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Gán DataPropertyName cho từng cột
            colMaCB.DataPropertyName = "MaCB";
            colHoTen.DataPropertyName = "HoTen";
            colGioDeTai.DataPropertyName = "GioDeTai";
            colGioGiaoTrinh.DataPropertyName = "GioGiaoTrinh";
            colGioCongBo.DataPropertyName = "GioCongBo";
            colTongGioNCKH.DataPropertyName = "TongGioNCKH";
            colGioDeTai.DefaultCellStyle.Format = "N2";
            colGioGiaoTrinh.DefaultCellStyle.Format = "N2";
            colGioCongBo.DefaultCellStyle.Format = "N2";
            colTongGioNCKH.DefaultCellStyle.Format = "N2";
            LoadTongHop();
        }
        // ===== LẤY DỮ LIỆU TỪ VIEW TongHopGioNCKH =====
        DataTable GetTongHopGio()
        {
            using var conn = new SqlConnection(connStr);
            string sql = @"
SELECT 
    MaCB,
    HoTen,
    GioDeTai,
    GioGiaoTrinh,
    GioCongBo,
    TongGioNCKH
FROM TongHopGioNCKH
ORDER BY HoTen";

            using var da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        void LoadTongHop()
        {
            dtTongHop = GetTongHopGio();
            white.DataSource = dtTongHop;
            CapNhatThongKeTong();
        }

        // ===== CẬP NHẬT TỔNG SỐ GV & TỔNG GIỜ =====
        void CapNhatThongKeTong()
        {
            if (dtTongHop == null || dtTongHop.Rows.Count == 0)
            {
                lblSoGV.Text = "0";
                lblTongGio.Text = "0";
                return;
            }

            int soGV = dtTongHop.Rows.Count;

            decimal tongGio = dtTongHop.AsEnumerable()
                .Sum(r => r.Field<decimal>("TongGioNCKH"));

            lblSoGV.Text = soGV.ToString();
            lblTongGio.Text = tongGio.ToString("N2");
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra lại DataTable
            if (dtTongHop == null || dtTongHop.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Chọn nơi lưu
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "TongHopGioNCKH.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                // 3. Tạo file Excel
                using (var package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add("TỔNG HỢP GIỜ NCKH");

                    int row = 1;

                    // --- Tiêu đề ---
                    ws.Cells[row, 1].Value = "BÁO CÁO TỔNG HỢP GIỜ NCKH";
                    ws.Cells[row, 1, row, 6].Merge = true;
                    ws.Cells[row, 1].Style.Font.Size = 18;
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // --- Thông tin tổng ---
                    row += 2;
                    ws.Cells[row, 1].Value = "Tổng số giảng viên:";
                    ws.Cells[row, 2].Value = lblSoGV.Text;
                    ws.Cells[row, 1].Style.Font.Bold = true;

                    ws.Cells[row + 1, 1].Value = "Tổng giờ NCKH:";
                    // ghi số, không ghi string để Excel hiểu là number
                    if (decimal.TryParse(lblTongGio.Text, out decimal tongGio))
                        ws.Cells[row + 1, 2].Value = (double)tongGio;
                    else
                        ws.Cells[row + 1, 2].Value = lblTongGio.Text;

                    ws.Cells[row + 1, 1].Style.Font.Bold = true;

                    // --- Bảng dữ liệu ---
                    row += 3;
                    ws.Cells[row, 1].Value = "Danh sách tổng hợp giờ NCKH";
                    ws.Cells[row, 1].Style.Font.Bold = true;

                    row += 2;

                    string[] headers = new string[]
                    {
                "Mã CB", "Họ tên",
                "Giờ đề tài","Giờ giáo trình",
                "Giờ công bố","Tổng giờ NCKH"
                    };

                    for (int col = 0; col < headers.Length; col++)
                    {
                        ws.Cells[row, col + 1].Value = headers[col];
                        ws.Cells[row, col + 1].Style.Font.Bold = true;
                        ws.Cells[row, col + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[row, col + 1].Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                        ws.Cells[row, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }

                    row++;

                    // 4. Ghi từng dòng dữ liệu
                    foreach (DataRow r in dtTongHop.Rows)
                    {
                        ws.Cells[row, 1].Value = r["MaCB"]?.ToString();
                        ws.Cells[row, 2].Value = r["HoTen"]?.ToString();

                        // Ép về double để Excel hiểu là số, format lại
                        ws.Cells[row, 3].Value = r["GioDeTai"] == DBNull.Value ? 0 : Convert.ToDouble(r["GioDeTai"]);
                        ws.Cells[row, 4].Value = r["GioGiaoTrinh"] == DBNull.Value ? 0 : Convert.ToDouble(r["GioGiaoTrinh"]);
                        ws.Cells[row, 5].Value = r["GioCongBo"] == DBNull.Value ? 0 : Convert.ToDouble(r["GioCongBo"]);
                        ws.Cells[row, 6].Value = r["TongGioNCKH"] == DBNull.Value ? 0 : Convert.ToDouble(r["TongGioNCKH"]);

                        ws.Cells[row, 3].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[row, 4].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[row, 5].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[row, 6].Style.Numberformat.Format = "#,##0.00";

                        for (int col = 1; col <= 6; col++)
                            ws.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        row++;
                    }

                    ws.Cells.AutoFitColumns();

                    // 5. LƯU TRỰC TIẾP BẰNG SaveAs (tránh rủi ro file rỗng)
                    var fi = new FileInfo(sfd.FileName);
                    package.SaveAs(fi);
                }

                MessageBox.Show("Xuất báo cáo thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

