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
    public partial class FrmDanhSachHoiDongCon : Form
    {
        string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        public string MaHoiDongDangChon { get; private set; }

        public FrmDanhSachHoiDongCon()
        {
            InitializeComponent();
        }

        private void FrmDanhSachHoiDongCon_Load(object sender, EventArgs e)
        {
            dgvHoiDong.AutoGenerateColumns = false;
            dgvHoiDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoiDong.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            dgvHoiDong.MultiSelect = false;
            LoadHoiDong();
            LoadComboBoxMaDT();
        }
        private void LoadHoiDong()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            string sql = @"
        SELECT MaHoiDong, MaDT, TenNhiemVu, NgayDanhGia
        FROM HoiDong";

            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvHoiDong.AutoGenerateColumns = false;
            dgvHoiDong.DataSource = dt;
        }
        private void dgvHoiDong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                SaveCurrentRow();
            }
        }
        private void SaveCurrentRow()
        {
            dgvHoiDong.EndEdit();

            var row = dgvHoiDong.CurrentRow;
            if (row == null || row.IsNewRow) return;

            // 1️⃣ Validate dữ liệu bắt buộc
            if (row.Cells["colMaHoiDong"].Value == null ||
                row.Cells["colMaDT"].Value == null ||
                row.Cells["colTenNV"].Value == null)
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Mã hội đồng, Mã đề tài và Tên nhiệm vụ",
                    "Thiếu dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string maHD = row.Cells["colMaHoiDong"].Value.ToString();
            string maDT = row.Cells["colMaDT"].Value.ToString(); // MaDT thật từ ComboBox
            string tenNV = row.Cells["colTenNV"].Value.ToString();

            if (!DateTime.TryParse(row.Cells["colNgayDG"].Value?.ToString(), out DateTime ngayDG))
            {
                MessageBox.Show("Ngày đánh giá không hợp lệ");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            // 2️⃣ Check trùng mã hội đồng
            string checkSql = "SELECT COUNT(*) FROM HoiDong WHERE MaHoiDong = @MaHD";
            using SqlCommand checkCmd = new SqlCommand(checkSql, conn);
            checkCmd.Parameters.Add("@MaHD", SqlDbType.VarChar).Value = maHD;

            if ((int)checkCmd.ExecuteScalar() > 0)
            {
                MessageBox.Show("Mã hội đồng đã tồn tại");
                return;
            }

            // 3️⃣ Insert
            string insertSql = @"
        INSERT INTO HoiDong (MaHoiDong, MaDT, TenNhiemVu, NgayDanhGia)
        VALUES (@MaHD, @MaDT, @Ten, @Ngay)
    ";

            using SqlCommand cmd = new SqlCommand(insertSql, conn);
            cmd.Parameters.Add("@MaHD", SqlDbType.VarChar).Value = maHD;
            cmd.Parameters.Add("@MaDT", SqlDbType.VarChar).Value = maDT; // QUAN TRỌNG
            cmd.Parameters.Add("@Ten", SqlDbType.NVarChar).Value = tenNV;
            cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngayDG;

            cmd.ExecuteNonQuery();
            MessageBox.Show("Đã lưu hội đồng");
        }
        private void LoadComboBoxMaDT()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            // Lấy cả MaDT và TenDeTai
            string sql = "SELECT MaDT, TenDeTai FROM dbo.DeTaiNCKH";
            using SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            // ✅ Nếu muốn hiển thị MÃ ĐỀ TÀI (đúng yêu cầu bạn)
            DataGridViewComboBoxColumn col =
                (DataGridViewComboBoxColumn)dgvHoiDong.Columns["colMaDT"];

            col.DataSource = dt;
            col.DisplayMember = "MaDT";   // HIỂN THỊ MÃ
            col.ValueMember = "MaDT";     // LƯU DB
        }
        private void dgvHoiDong_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DeleteCurrentHoiDong();
        }
        private void DeleteCurrentHoiDong()
        {
            var row = dgvHoiDong.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn hội đồng cần xóa");
                return;
            }

            string maHD = row.Cells["colMaHoiDong"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Không xác định được Mã hội đồng");
                return;
            }

            DialogResult dr = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hội đồng [{maHD}] không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (dr != DialogResult.Yes) return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                // 1. XÓA BẢNG CON: Thành viên hội đồng
                string deleteTV = "DELETE FROM ThanhVienHoiDong WHERE MaHoiDong = @MaHD";
                using (SqlCommand cmd = new SqlCommand(deleteTV, conn, tran))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.VarChar).Value = maHD;
                    cmd.ExecuteNonQuery();
                }

                // 2. XÓA BẢNG CON: Kết quả / đánh giá hội đồng
                string deleteDG = "DELETE FROM DanhGiaHoiDong WHERE MaHoiDong = @MaHD";
                using (SqlCommand cmd = new SqlCommand(deleteDG, conn, tran))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.VarChar).Value = maHD;
                    cmd.ExecuteNonQuery();
                }

                // 3. XÓA CHÍNH HỘI ĐỒNG
                string deleteHD = "DELETE FROM HoiDong WHERE MaHoiDong = @MaHD";
                using (SqlCommand cmd = new SqlCommand(deleteHD, conn, tran))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.VarChar).Value = maHD;
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
                MessageBox.Show("Đã xóa hội đồng");

                LoadHoiDong(); // load lại danh sách sau khi xóa
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Không thể xóa hội đồng.\nChi tiết: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            UpdateCurrentHoiDong();
        }
        private void UpdateCurrentHoiDong()
        {
            dgvHoiDong.EndEdit(); // 🔥 BẮT BUỘC (commit ComboBox)

            var row = dgvHoiDong.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn hội đồng cần sửa");
                return;
            }

            // 🔒 KHÔNG CHO SỬA MÃ HỘI ĐỒNG
            string maHD = row.Cells["colMaHoiDong"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Không xác định được Mã hội đồng");
                return;
            }
            string maDT = row.Cells["colMaDT"].Value.ToString();
            string tenNV = row.Cells["colTenNV"].Value?.ToString();
            // ✅ BẮT BUỘC CHỌN ĐỀ TÀI
            if (row.Cells["colMaDT"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn đề tài");
                return;
            }
            if (row.Cells["colTenNV"].Value == null || string.IsNullOrWhiteSpace(row.Cells["colTenNV"].Value.ToString()))
            {
                MessageBox.Show("Vui lòng nhập Tên nhiệm vụ");
                dgvHoiDong.CurrentCell = row.Cells["colTenNV"];
                return;
            }

            if (row.Cells["colNgayDG"].Value == null || !DateTime.TryParse(row.Cells["colNgayDG"].Value.ToString(), out DateTime ngayDG))
            {
                MessageBox.Show("Vui lòng nhập Ngày đánh giá hợp lệ");
                dgvHoiDong.CurrentCell = row.Cells["colNgayDG"];
                return;
            }

            DialogResult dr = MessageBox.Show(
                $"Bạn có chắc chắn muốn sửa hội đồng [{maHD}] không?",
                "Xác nhận sửa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dr != DialogResult.Yes) return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            try
            {
                // 🔐 CHECK FK: MaDT có tồn tại không
                string checkDT = "SELECT COUNT(*) FROM dbo.DeTaiNCKH WHERE MaDT = @MaDT";
                using (SqlCommand checkCmd = new SqlCommand(checkDT, conn))
                {
                    checkCmd.Parameters.Add("@MaDT", SqlDbType.VarChar).Value = maDT;
                    if ((int)checkCmd.ExecuteScalar() == 0)
                    {
                        MessageBox.Show("Đề tài không tồn tại trong hệ thống");
                        return;
                    }
                }

                // ✏️ UPDATE
                string updateSql = @"
            UPDATE HoiDong
            SET MaDT = @MaDT,
                TenNhiemVu = @Ten,
                NgayDanhGia = @Ngay
            WHERE MaHoiDong = @MaHD
        ";

                using SqlCommand cmd = new SqlCommand(updateSql, conn);
                cmd.Parameters.Add("@MaHD", SqlDbType.VarChar).Value = maHD;
                cmd.Parameters.Add("@MaDT", SqlDbType.VarChar).Value = maDT;
                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar).Value = tenNV ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Ngay", SqlDbType.Date).Value = ngayDG;

                cmd.ExecuteNonQuery();

                MessageBox.Show("Cập nhật hội đồng thành công");
                LoadHoiDong(); // reload lại danh sách
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể sửa hội đồng.\nChi tiết: " + ex.Message);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            SaveCurrentRow();
        }
        public string SelectedMaHoiDong
        {
            get
            {
                if (dgvHoiDong.CurrentRow == null)
                    return null;

                return dgvHoiDong.CurrentRow
                    .Cells["colMaHoiDong"].Value?.ToString();
            }
        }
        public string GetSelectedMaHoiDong()
        {
            if (dgvHoiDong.CurrentRow == null)
                return null;

            return dgvHoiDong.CurrentRow
                .Cells["colMaHoiDong"]
                .Value?.ToString();
        }

        private void dgvHoiDong_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoiDong.CurrentRow == null) return;
            MaHoiDongDangChon =
                dgvHoiDong.CurrentRow.Cells["colMaHoiDong"].Value?.ToString();
        }
    }
}
