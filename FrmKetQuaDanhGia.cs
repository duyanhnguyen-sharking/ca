using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginRegisterWinform
{
    public partial class FrmKetQuaDanhGia : Form
    {
        private string _maHoiDong;
        private string _maCB;

        string connStr =
            @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
              Database=NigeriaBasketballAssociation;
              Trusted_Connection=True;
              TrustServerCertificate=True;";
        public FrmKetQuaDanhGia()
        {
            InitializeComponent();

        }
        public FrmKetQuaDanhGia(string maHoiDong, string MaCB) : this()
        {
            _maHoiDong = maHoiDong;
            _maCB = MaCB;
        }


        private void FrmKetQuaDanhGia_Load(object sender, EventArgs e)
        {
            dgvKetQuaDanhGia.AutoGenerateColumns = false;
            LoadHoiDong();

            // Nếu mở form có truyền _maHoiDong thì select đúng hội đồng đó
            if (!string.IsNullOrWhiteSpace(_maHoiDong))
                cboHoiDong.SelectedValue = _maHoiDong;

            // Lấy hội đồng hiện tại từ combobox
            _maHoiDong = cboHoiDong.SelectedValue?.ToString();

            // Load dữ liệu theo hội đồng
            LoadThongTinHoiDong(_maHoiDong);
            LoadBangKetQua(_maHoiDong);
            CapNhatTongHop(_maHoiDong);
            UpdateQuyenUI();

            // Check quyền (đúng theo DB của bạn: HV_TS / PGS / GS)
            if (!KiemTraQuyenDanhGia(_maHoiDong, _maCB))
            {
                rdoThongQua.Enabled = false;
                rdoKhongThongQua.Enabled = false;
                btnLuuDanhGia.Enabled = false;
                MessageBox.Show("Chỉ Tiến sĩ (HV_TS) / PGS / GS và phải là thành viên hội đồng mới được đánh giá");
            }
            if (!KiemTraQuyenDanhGia(_maHoiDong, _maCB))
            {
                rdoThongQua.Enabled = false;
                rdoKhongThongQua.Enabled = false;
                btnLuuDanhGia.Enabled = false;

                MessageBox.Show("Chỉ Tiến sĩ (HV_TS) / PGS / GS mới được đánh giá");
            }
            else
            {
                rdoThongQua.Enabled = true;
                rdoKhongThongQua.Enabled = true;
                btnLuuDanhGia.Enabled = true;
            }
        }
        private void LoadHoiDong()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            string sql = "SELECT MaHoiDong FROM HoiDong ORDER BY MaHoiDong";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboHoiDong.DataSource = dt;
            cboHoiDong.DisplayMember = "MaHoiDong";
            cboHoiDong.ValueMember = "MaHoiDong";
        }

        private void dgvKetQuaDanhGia_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvKetQuaDanhGia.Columns[e.ColumnIndex].Name == "colKetQua" && e.Value != null)
            {
                string kq = e.Value.ToString();
                if (kq == "Thông qua")
                {
                    e.CellStyle.BackColor = Color.FromArgb(46, 204, 113);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (kq == "Không thông qua")
                {
                    e.CellStyle.BackColor = Color.FromArgb(231, 76, 60);
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }
        private void cboHoiDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHoiDong.SelectedValue == null) return;

            _maHoiDong = cboHoiDong.SelectedValue.ToString();

            LoadThongTinHoiDong(_maHoiDong);
            LoadBangKetQua(_maHoiDong);
            CapNhatTongHop(_maHoiDong);
            UpdateQuyenUI();
        }
        private void LoadThongTinHoiDong(string maHoiDong)
        {
            if (string.IsNullOrWhiteSpace(maHoiDong)) return;

            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"
                SELECT hd.MaDT, dt.TenDeTai, hd.TenNhiemVu
                FROM HoiDong hd
                JOIN DeTaiNCKH dt ON hd.MaDT = dt.MaDT
                WHERE hd.MaHoiDong = @MaHD";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHoiDong);

            conn.Open();
            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                string maDT = rd["MaDT"]?.ToString() ?? "";
                string tenDT = rd["TenDeTai"]?.ToString() ?? "";
                string tenNV = rd["TenNhiemVu"]?.ToString() ?? "";

                // Bạn muốn hiển thị Mã đề tài hay Tên đề tài?
                // Nếu chỉ muốn Mã đề tài: txtDeTai.Text = maDT;
                txtDeTai.Text = $"{maDT} - {tenDT}";
                txtNhiemVu.Text = tenNV;
            }
            else
            {
                txtDeTai.Text = "";
                txtNhiemVu.Text = "";
            }
        }
        private void btnXemKetQua_Click(object sender, EventArgs e)
        {
            string maHD = cboHoiDong.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Vui lòng chọn hội đồng");
                return;
            }

            _maHoiDong = maHD;
            LoadThongTinHoiDong(_maHoiDong);
            LoadBangKetQua(_maHoiDong);
            CapNhatTongHop(_maHoiDong);
        }
        private void LoadBangKetQua(string maHoiDong)
        {
            if (string.IsNullOrWhiteSpace(maHoiDong)) return;

            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"
        SELECT 
            tv.MaHoiDong,
            tv.MaCB,
            gv.HoTen,
            -- mỗi người tối đa 1 phiếu, có phiếu => 1, chưa bầu => 0
            CASE WHEN dg.KetQua IS NULL THEN 0 ELSE 1 END AS TongPhieu,
            tv.ChucDanhHoiDong,
            dg.KetQua
        FROM ThanhVienHoiDong tv
        JOIN GiangVien gv ON tv.MaCB = gv.MaCB
        LEFT JOIN DanhGiaHoiDong dg
            ON tv.MaHoiDong = dg.MaHoiDong AND tv.MaCB = dg.MaCB
        WHERE tv.MaHoiDong = @MaHD
        ORDER BY 
            CASE tv.ChucDanhHoiDong
                WHEN N'Chủ tịch' THEN 1
                WHEN N'Phó chủ tịch' THEN 2
                WHEN N'Thư ký' THEN 3
                WHEN N'Phản biện' THEN 4
                WHEN N'Ủy viên' THEN 5
                ELSE 99
            END, tv.MaCB";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHoiDong);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvKetQuaDanhGia.AutoGenerateColumns = false;
            dgvKetQuaDanhGia.DataSource = dt;
        }

        private void btnLuuDanhGia_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra quyền + người đang đăng nhập
            if (!KiemTraQuyenDanhGia(_maHoiDong, _maCB))
            {
                MessageBox.Show("Bạn không có quyền đánh giá");
                return;
            }

            if (string.IsNullOrWhiteSpace(_maCB))
            {
                MessageBox.Show("Không xác định được người đánh giá (MaCB).");
                return;
            }

            if (cboHoiDong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn hội đồng.");
                return;
            }

            string maHD = cboHoiDong.SelectedValue.ToString();

            // 2. Lấy kết quả từ 2 radio
            if (!rdoThongQua.Checked && !rdoKhongThongQua.Checked)
            {
                MessageBox.Show("Vui lòng chọn Thông qua hoặc Không thông.");
                return;
            }

            string ketQua = rdoThongQua.Checked ? "Thông qua" : "Không thông qua";

            // 3. Ghi (INSERT / UPDATE) vào bảng DanhGiaHoiDong
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // kiểm tra đã bầu chưa
                string checkSql = @"
            SELECT COUNT(*) 
            FROM DanhGiaHoiDong 
            WHERE MaHoiDong = @MaHD AND MaCB = @MaCB";

                int count;
                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@MaHD", maHD);
                    checkCmd.Parameters.AddWithValue("@MaCB", _maCB);
                    count = (int)checkCmd.ExecuteScalar();
                }

                string sqlExec;

                if (count > 0)
                {
                    // cập nhật phiếu cũ
                    sqlExec = @"
                UPDATE DanhGiaHoiDong
                SET KetQua = @KQ
                WHERE MaHoiDong = @MaHD AND MaCB = @MaCB";
                }
                else
                {
                    // thêm phiếu mới
                    sqlExec = @"
                INSERT INTO DanhGiaHoiDong (MaHoiDong, MaCB, KetQua)
                VALUES (@MaHD, @MaCB, @KQ)";
                }

                using (SqlCommand cmd = new SqlCommand(sqlExec, conn))
                {
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.Parameters.AddWithValue("@MaCB", _maCB);
                    cmd.Parameters.AddWithValue("@KQ", ketQua);
                    cmd.ExecuteNonQuery();
                }
            }

            // 4. Load lại lưới + tổng hợp
            LoadBangKetQua(maHD);
            CapNhatTongHop(maHD);

            MessageBox.Show("Đã lưu đánh giá.");

        }
        private void CapNhatTongHop(string maHoiDong)
        {
            if (string.IsNullOrWhiteSpace(maHoiDong)) return;

            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"
        SELECT 
            COUNT(*) AS TongThanhVien,
            COUNT(dg.KetQua) AS TongDaBau,
            SUM(CASE WHEN dg.KetQua = N'Thông qua' THEN 1 ELSE 0 END) AS ThongQua
        FROM ThanhVienHoiDong tv
        LEFT JOIN DanhGiaHoiDong dg
            ON tv.MaHoiDong = dg.MaHoiDong AND tv.MaCB = dg.MaCB
        WHERE tv.MaHoiDong = @MaHD";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHoiDong);

            conn.Open();
            using var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                int tongTV = rd.IsDBNull(0) ? 0 : rd.GetInt32(0);
                int daBau = rd.IsDBNull(1) ? 0 : rd.GetInt32(1);
                int thongQua = rd.IsDBNull(2) ? 0 : rd.GetInt32(2);

                lblTongPhieu.Text = $"Tổng phiếu: {daBau}/{tongTV}";
                lblThongQua.Text = $"Thông qua: {thongQua}";

                if (thongQua >= 3)
                {
                    lblKetLuan.Text = "KẾT LUẬN: ĐẠT";
                    lblKetLuan.ForeColor = Color.Green;
                }
                else
                {
                    lblKetLuan.Text = "KẾT LUẬN: KHÔNG ĐẠT";
                    lblKetLuan.ForeColor = Color.Red;
                }
            }
        }
        private bool KiemTraQuyenDanhGia(string maHoiDong, string maCB)
        {
            if (string.IsNullOrWhiteSpace(maCB)) return false;

            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"SELECT HocVi, HocHam FROM GiangVien WHERE MaCB = @MaCB";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaCB", maCB.Trim());

            conn.Open();
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return false;

            string hocVi = rd["HocVi"]?.ToString();   // ví dụ: HV_TS
            string hocHam = rd["HocHam"]?.ToString(); // ví dụ: PGS / GS

            // ✅ ĐÚNG THEO DB CỦA BẠN
            return hocVi == "HV_TS" || hocHam == "PGS" || hocHam == "GS";
        }
        private void UpdateQuyenUI()
        {
            bool ok = KiemTraQuyenDanhGia(_maHoiDong, _maCB);
            rdoThongQua.Enabled = ok;
            rdoKhongThongQua.Enabled = ok;
            btnLuuDanhGia.Enabled = ok;
        }

        private void dgvKetQuaDanhGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKetQuaDanhGia.Rows[e.RowIndex];
            var maCB = row.Cells["colMaCB"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maCB)) return;

            // 👉 Giờ _maCB luôn là cán bộ đang được bôi đen
            _maCB = maCB;

            // Đổ kết quả đang có của dòng đó lên 2 radio
            string ketQua = row.Cells["colKetQua"].Value?.ToString();
            rdoThongQua.Checked = (ketQua == "Thông qua");
            rdoKhongThongQua.Checked = (ketQua == "Không thông qua");

            // Cập nhật quyền theo người này (HV_TS / PGS / GS)
            UpdateQuyenUI();
        }
    }
}
