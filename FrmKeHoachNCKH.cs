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
    public partial class FrmKeHoachNCKH : Form
    {
        private readonly string connStr =
            @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
              Database=NigeriaBasketballAssociation;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        // Lưu mã nhiệm vụ đang chọn để cập nhật
        private int? _selectedMaNhiemVu = null;

        public FrmKeHoachNCKH()
        {
            InitializeComponent();

            // chọn nguyên dòng, không chọn nhiều
            dgvNhiemVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhiemVu.MultiSelect = false;

            // khi đổi đề tài → load lại nhiệm vụ
            cboDeTai.SelectionChangeCommitted += (s, e) =>
            {
                LoadNhiemVu();
                ClearNhiemVuInput();
            };
        }
        void LoadDeTai()
        {
            const string sql = @"
SELECT MaDT, TenDeTai 
FROM DeTaiNCKH 
ORDER BY MaDT";

            using (var conn = new SqlConnection(connStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                var dt = new DataTable();
                da.Fill(dt);

                cboDeTai.DataSource = dt;
                cboDeTai.DisplayMember = "TenDeTai";
                cboDeTai.ValueMember = "MaDT";
            }
        }

        void LoadNhiemVu()
        {
            if (cboDeTai.SelectedValue == null) return;

            const string sql = @"
SELECT 
    MaNhiemVu,
    MaDT,
    NoiDung,
    KetQuaCanDat,
    ThoiGianBatDau,
    ThoiHanHoanThanh,
    TrangThai
FROM NhiemVuDeTai
WHERE MaDT = @MaDT
ORDER BY MaNhiemVu DESC";

            BindDgvNhiemVu(sql);
        }
        private void LoadNhiemVuDangLam()
        {
            if (cboDeTai.SelectedValue == null) return;

            const string sql = @"
SELECT 
    MaNhiemVu,
    MaDT,
    NoiDung,
    KetQuaCanDat,
    ThoiGianBatDau,
    ThoiHanHoanThanh,
    TrangThai
FROM NhiemVuDeTai
WHERE MaDT = @MaDT
  AND TrangThai = N'Đang thực hiện'
ORDER BY MaNhiemVu DESC";

            BindDgvNhiemVu(sql);
        }
        private void BindDgvNhiemVu(string sql)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDT", SqlDbType.VarChar, 20)
                    .Value = cboDeTai.SelectedValue.ToString();

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                dgvNhiemVu.AutoGenerateColumns = false;   // dùng cột đã thiết kế
                dgvNhiemVu.DataSource = dt;

                _selectedMaNhiemVu = null;
                dgvNhiemVu.ClearSelection();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboDeTai.SelectedValue == null)
            {
                MessageBox.Show("Chọn đề tài trước khi thêm nhiệm vụ.");
                return;
            }

            if (dtKetThuc.Value.Date < dtBatDau.Value.Date)
            {
                MessageBox.Show("Thời hạn phải lớn hơn hoặc bằng thời gian bắt đầu.");
                return;
            }

            const string sql = @"
INSERT INTO NhiemVuNCKH
    (MaDT, NoiDung, KetQuaCanDat, ThoiGianBatDau, ThoiHanHoanThanh, TinhTrang)
VALUES
    (@MaDT, @NoiDung, @KetQua, @BatDau, @KetThuc, N'Chưa triển khai')";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDT", cboDeTai.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@NoiDung",
                    string.IsNullOrWhiteSpace(txtNoiDung.Text)
                        ? (object)DBNull.Value
                        : txtNoiDung.Text.Trim());
                cmd.Parameters.AddWithValue("@KetQua",
                    string.IsNullOrWhiteSpace(txtKetQua.Text)
                        ? (object)DBNull.Value
                        : txtKetQua.Text.Trim());
                cmd.Parameters.AddWithValue("@BatDau", dtBatDau.Value.Date);
                cmd.Parameters.AddWithValue("@KetThuc", dtKetThuc.Value.Date);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadNhiemVu();       // reload dgv chung
            ClearNhiemVuInput(); // reset khung nhập
            MessageBox.Show("Đã thêm nhiệm vụ.");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (_selectedMaNhiemVu == null)
            {
                MessageBox.Show("Chọn 1 nhiệm vụ trong bảng để cập nhật.");
                return;
            }

            if (dtKetThuc.Value.Date < dtBatDau.Value.Date)
            {
                MessageBox.Show("Thời hạn phải lớn hơn hoặc bằng thời gian bắt đầu.");
                return;
            }

            const string sql = @"
UPDATE NhiemVuNCKH
SET NoiDung          = @NoiDung,
    KetQuaCanDat     = @KetQua,
    ThoiGianBatDau   = @BatDau,
    ThoiHanHoanThanh = @KetThuc
WHERE MaNhiemVu = @MaNV";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@NoiDung",
                    string.IsNullOrWhiteSpace(txtNoiDung.Text)
                        ? (object)DBNull.Value
                        : txtNoiDung.Text.Trim());
                cmd.Parameters.AddWithValue("@KetQua",
                    string.IsNullOrWhiteSpace(txtKetQua.Text)
                        ? (object)DBNull.Value
                        : txtKetQua.Text.Trim());
                cmd.Parameters.AddWithValue("@BatDau", dtBatDau.Value.Date);
                cmd.Parameters.AddWithValue("@KetThuc", dtKetThuc.Value.Date);
                cmd.Parameters.AddWithValue("@MaNV", _selectedMaNhiemVu.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadNhiemVu();       // vẫn dùng lưới chung
            ClearNhiemVuInput();
            MessageBox.Show("Đã cập nhật nhiệm vụ.");
        }

        private void cboDeTai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadNhiemVu();
            if (cboDeTai.SelectedValue == null) return;

            LoadNhiemVuDangLam();
            ClearNhiemVuInput();
        }



        private void ClearNhiemVuInput()
        {
            _selectedMaNhiemVu = null;
            txtNoiDung.Clear();
            txtKetQua.Clear();
            dtBatDau.Value = DateTime.Today;
            dtKetThuc.Value = DateTime.Today;
            dgvNhiemVu.ClearSelection();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhiemVu.CurrentRow == null || dgvNhiemVu.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Chọn 1 nhiệm vụ để xóa");
                return;
            }

            var row = dgvNhiemVu.CurrentRow;
            var drv = row.DataBoundItem as DataRowView;
            if (drv == null || drv["MaNhiemVu"] == DBNull.Value)
            {
                MessageBox.Show("Không lấy được mã nhiệm vụ để xóa");
                return;
            }

            int maNhiemVu = Convert.ToInt32(drv["MaNhiemVu"]);

            if (MessageBox.Show("Xóa nhiệm vụ này (kèm toàn bộ lịch sử gia hạn)?",
                                "Xác nhận",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Xóa lịch sử gia hạn
                        using (var cmd1 = new SqlCommand(
                            "DELETE FROM GiaHanNhiemVu WHERE MaNhiemVu = @MaNV", conn, tran))
                        {
                            cmd1.Parameters.AddWithValue("@MaNV", maNhiemVu);
                            cmd1.ExecuteNonQuery();
                        }

                        // 2. Xóa nhiệm vụ
                        using (var cmd2 = new SqlCommand(
                            "DELETE FROM NhiemVuNCKH WHERE MaNhiemVu = @MaNV", conn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@MaNV", maNhiemVu);
                            cmd2.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }

            LoadNhiemVu();      // hoặc LoadNhiemVuDangLam();
            ClearNhiemVuInput();
            MessageBox.Show("Đã xóa nhiệm vụ");
        }

        private void FrmKeHoachNCKH_Load(object sender, EventArgs e)
        {
            LoadDeTai();

            if (cboDeTai.Items.Count > 0)
                cboDeTai.SelectedIndex = 0;   // sự kiện sẽ tự gọi LoadNhiemVu()
            else
                LoadNhiemVu();
        }

        private void dgvNhiemVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var drv = dgvNhiemVu.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            if (drv["MaNhiemVu"] == DBNull.Value) return;
            _selectedMaNhiemVu = Convert.ToInt32(drv["MaNhiemVu"]);

            txtNoiDung.Text = drv["NoiDung"]?.ToString() ?? "";
            txtKetQua.Text = drv["KetQuaCanDat"]?.ToString() ?? "";

            if (drv["ThoiGianBatDau"] != DBNull.Value)
                dtBatDau.Value = Convert.ToDateTime(drv["ThoiGianBatDau"]);
            if (drv["ThoiHanHoanThanh"] != DBNull.Value)
                dtKetThuc.Value = Convert.ToDateTime(drv["ThoiHanHoanThanh"]);
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            if (_selectedMaNhiemVu == null)
            {
                MessageBox.Show("Chọn 1 nhiệm vụ để đánh dấu hoàn thành.");
                return;
            }

            const string sql = @"
        UPDATE NhiemVuNCKH
        SET TinhTrang = N'Hoàn thành'
        WHERE MaNhiemVu = @MaNV";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNV", _selectedMaNhiemVu.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // reload lại để view NhiemVuDeTai tính lại TrangThai = 'Hoàn thành'
            LoadNhiemVu();
            MessageBox.Show("Đã đánh dấu nhiệm vụ hoàn thành.");
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cboDeTai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một đề tài trước khi xem nhiệm vụ");
                return;
            }
            LoadNhiemVu();
            ClearNhiemVuInput();  // reset ô nhập bên dưới
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // xóa thông tin đang nhập
            ClearNhiemVuInput();

            // bỏ chọn dòng trong lưới
            dgvNhiemVu.ClearSelection();

            // nếu muốn xóa luôn toàn bộ nhiệm vụ đang hiển thị thì:
             dgvNhiemVu.DataSource = null;

            // nếu muốn bỏ chọn đề tài luôn (cho phép chọn đề tài khác từ đầu)
             cboDeTai.SelectedIndex = -1;
        }
    }
}

