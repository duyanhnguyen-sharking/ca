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
    public partial class FrmGiaoTrinh : Form
    {

        string connStr =
        @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";
        public FrmGiaoTrinh()
        {
            InitializeComponent();
        }
        private DataGridViewColumn FindColumnByProperty(string dataPropertyName)
        {
            foreach (DataGridViewColumn col in dgvGiaoTrinh.Columns)
            {
                if (string.Equals(col.DataPropertyName, dataPropertyName,
                                  StringComparison.OrdinalIgnoreCase))
                    return col;
            }
            return null;
        }
        private object GetCellValueByProperty(DataGridViewRow row, string dataPropertyName)
        {
            var col = FindColumnByProperty(dataPropertyName);
            if (col == null) return null;
            return row.Cells[col.Index].Value;
        }

        void LoadCapDoDaoTao()
        {
            using var conn = new SqlConnection(connStr);
            using var da = new SqlDataAdapter("SELECT MaCapDo, TenCapDo FROM CapDoDaoTao", conn);
            var dt = new DataTable();
            da.Fill(dt);

            cbCapDo.DataSource = null;
            cbCapDo.Items.Clear();

            cbCapDo.DisplayMember = "TenCapDo";
            cbCapDo.ValueMember = "MaCapDo";
            cbCapDo.DataSource = dt;
            cbCapDo.SelectedIndex = -1;
        }
        void LoadGiaoTrinh()
        {
            using var conn = new SqlConnection(connStr);

            string sql = @"
        SELECT
            gt.MaGTrinh,
            gt.TenGTrinh,
            gt.ChuyenNganh,
            gt.CapDoDaoTao,
            cd.TenCapDo,
            gt.Keywords,
            gt.TongGioKhoaHoc,

            tg.MaCB,
            gv.HoTen AS GiangVien,
            tg.VaiTro,
            tg.TyLeDongGop,

            ISNULL(td.GiaoNhiemVu, 0)        AS GiaoNhiemVu,
            ISNULL(td.BienSoanNoiDung, 0)    AS BienSoanNoiDung,
            ISNULL(td.ThamDinhNoiDung, 0)    AS ThamDinhNoiDung,
            ISNULL(td.GopYPhanBien, 0)       AS GopYPhanBien,
            ISNULL(td.SuaNoiDungThamDinh, 0) AS SuaNoiDungThamDinh,
            ISNULL(td.InAnPhatHanh, 0)       AS InAnPhatHanh
        FROM GiaoTrinh gt
        LEFT JOIN CapDoDaoTao cd ON gt.CapDoDaoTao = cd.MaCapDo
        LEFT JOIN GiaoTrinh_TacGia tg ON gt.MaGTrinh = tg.MaGTrinh
        LEFT JOIN GiangVien gv ON tg.MaCB = gv.MaCB
        LEFT JOIN GiaoTrinh_TienDo td ON gt.MaGTrinh = td.MaGTrinh
        ORDER BY gt.MaGTrinh;";

            using var da = new SqlDataAdapter(sql, conn);
            var dt = new DataTable();
            da.Fill(dt);

            dgvGiaoTrinh.AutoGenerateColumns = false;   // 👉 dùng cột designer
            dgvGiaoTrinh.DataSource = dt;
        }

        private void FrmGiaoTrinh_Load(object sender, EventArgs e)
        {
            LoadCapDoDaoTao();
            LoadGiaoTrinh();
            LoadGiangVien();
            dgvGiaoTrinh.CellClick += dgvGiaoTrinh_CellClick;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaGT.Text.Trim();
            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show("Vui lòng nhập mã giáo trình");
                return;
            }

            if (cbCapDo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn cấp đào tạo");
                return;
            }

            decimal gio = decimal.TryParse(txtTongGio.Text.Trim(), out var g) ? g : 0;

            using var conn = new SqlConnection(connStr);

            string sql = @"
INSERT INTO GiaoTrinh(MaGTrinh, TenGTrinh, ChuyenNganh, CapDoDaoTao, Keywords, TongGioKhoaHoc)
VALUES(@Ma,@Ten,@CN,@Cap,@Key,@Gio)";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", ma);
            cmd.Parameters.AddWithValue("@Ten", txtTenGT.Text.Trim());
            cmd.Parameters.AddWithValue("@CN", txtChuyenNganh.Text.Trim());
            cmd.Parameters.AddWithValue("@Cap", cbCapDo.SelectedValue.ToString()); // ✅ MÃ
            cmd.Parameters.AddWithValue("@Key", txtKeywords.Text.Trim());
            cmd.Parameters.AddWithValue("@Gio", gio);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiaoTrinh();
            MessageBox.Show("Đã thêm giáo trình");
        }
        void LoadGiangVien()
        {
            using var conn = new SqlConnection(connStr);
            using var da = new SqlDataAdapter("SELECT MaCB, HoTen FROM GiangVien", conn);
            var dt = new DataTable();
            da.Fill(dt);

            cbGiangVien.DisplayMember = "HoTen";
            cbGiangVien.ValueMember = "MaCB";
            cbGiangVien.DataSource = dt;
            cbGiangVien.SelectedIndex = -1;

        }

        private void btnThemTacGia_Click(object sender, EventArgs e)
        {

            string maGTrinh = txtMaGT.Text.Trim();
            if (string.IsNullOrWhiteSpace(maGTrinh))
            {
                MessageBox.Show("Vui lòng chọn/nhập mã giáo trình");
                return;
            }

            if (cbGiangVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn giảng viên");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtVaiTro.Text))
            {
                MessageBox.Show("Vui lòng nhập vai trò");
                return;
            }

            string maCB = cbGiangVien.SelectedValue.ToString().Trim();

            using var conn = new SqlConnection(connStr);
            conn.Open();

            // chống trùng tác giả trong cùng giáo trình
            using (var check = new SqlCommand(
                "SELECT COUNT(*) FROM GiaoTrinh_TacGia WHERE MaGTrinh=@MaGT AND MaCB=@MaCB", conn))
            {
                check.Parameters.AddWithValue("@MaGT", maGTrinh);
                check.Parameters.AddWithValue("@MaCB", maCB);

                if ((int)check.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Giảng viên đã tồn tại trong danh sách tác giả");
                    return;
                }
            }

            string sql = @"
INSERT INTO GiaoTrinh_TacGia(MaGTrinh, MaCB, VaiTro, TyLeDongGop)
VALUES(@MaGTrinh,@MaCB,@VaiTro,@TyLe)";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaGTrinh", maGTrinh);
            cmd.Parameters.AddWithValue("@MaCB", maCB);
            cmd.Parameters.AddWithValue("@VaiTro", txtVaiTro.Text.Trim());
            cmd.Parameters.AddWithValue("@TyLe", numTyLe.Value);

            cmd.ExecuteNonQuery();

            LoadGiaoTrinh();
            MessageBox.Show("Đã thêm tác giả");
        }


        private void btnLuuTienDo_Click(object sender, EventArgs e)
        {
            string maGT = txtMaGT.Text.Trim();
            if (string.IsNullOrWhiteSpace(maGT))
            {
                MessageBox.Show("Vui lòng chọn giáo trình");
                return;
            }

            using var conn = new SqlConnection(connStr);
            conn.Open();

            // giáo trình phải tồn tại
            using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM GiaoTrinh WHERE MaGTrinh=@Ma", conn))
            {
                checkCmd.Parameters.AddWithValue("@Ma", maGT);
                if ((int)checkCmd.ExecuteScalar() == 0)
                {
                    MessageBox.Show("Giáo trình chưa tồn tại");
                    return;
                }
            }

            string sql = @"
IF EXISTS (SELECT 1 FROM GiaoTrinh_TienDo WHERE MaGTrinh=@Ma)
    UPDATE GiaoTrinh_TienDo SET
        GiaoNhiemVu=@A, BienSoanNoiDung=@B, ThamDinhNoiDung=@C,
        GopYPhanBien=@D, SuaNoiDungThamDinh=@E, InAnPhatHanh=@F
    WHERE MaGTrinh=@Ma
ELSE
    INSERT INTO GiaoTrinh_TienDo(MaGTrinh, GiaoNhiemVu, BienSoanNoiDung, ThamDinhNoiDung, GopYPhanBien, SuaNoiDungThamDinh, InAnPhatHanh)
    VALUES (@Ma,@A,@B,@C,@D,@E,@F);";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Ma", maGT);
            cmd.Parameters.AddWithValue("@A", chkGiaoNV.Checked);
            cmd.Parameters.AddWithValue("@B", chkBienSoan.Checked);
            cmd.Parameters.AddWithValue("@C", chkThamDinh.Checked);
            cmd.Parameters.AddWithValue("@D", chkGopY.Checked);
            cmd.Parameters.AddWithValue("@E", chkSuaND.Checked);
            cmd.Parameters.AddWithValue("@F", chkInAn.Checked);

            cmd.ExecuteNonQuery();

            LoadGiaoTrinh();
            MessageBox.Show("Đã lưu tiến độ");
        }

        private void tabGiaoTrinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabGiaoTrinh.SelectedTab == tabThongTinGT)
            {
                LoadGiaoTrinh();
            }
            else if (tabGiaoTrinh.SelectedTab == tabTacGia)
            {
            }
        }

        private void dgvGiaoTrinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = dgvGiaoTrinh.Rows[e.RowIndex];

            // --- Thông tin giáo trình ---
            txtMaGT.Text = GetCellValueByProperty(r, "MaGTrinh")?.ToString();
            txtTenGT.Text = GetCellValueByProperty(r, "TenGTrinh")?.ToString();
            txtChuyenNganh.Text = GetCellValueByProperty(r, "ChuyenNganh")?.ToString();
            txtKeywords.Text = GetCellValueByProperty(r, "Keywords")?.ToString();
            txtTongGio.Text = GetCellValueByProperty(r, "TongGioKhoaHoc")?.ToString();

            var capDo = GetCellValueByProperty(r, "CapDoDaoTao")?.ToString();
            if (!string.IsNullOrEmpty(capDo))
                cbCapDo.SelectedValue = capDo;

            // --- Tiến độ ---
            bool GetBool(string prop)
            {
                var v = GetCellValueByProperty(r, prop);
                return v != null && v != DBNull.Value && Convert.ToBoolean(v);
            }

            chkGiaoNV.Checked = GetBool("GiaoNhiemVu");
            chkBienSoan.Checked = GetBool("BienSoanNoiDung");
            chkThamDinh.Checked = GetBool("ThamDinhNoiDung");
            chkGopY.Checked = GetBool("GopYPhanBien");
            chkSuaND.Checked = GetBool("SuaNoiDungThamDinh");
            chkInAn.Checked = GetBool("InAnPhatHanh");

            // ---------- TÁC GIẢ ----------
            // MaCB, VaiTro, TyLeDongGop lấy từ SELECT
            var maCB = GetCellValueByProperty(r, "MaCB")?.ToString();
            var vaiTro = GetCellValueByProperty(r, "VaiTro")?.ToString();
            var tyLe = GetCellValueByProperty(r, "TyLeDongGop");

            // chọn đúng giảng viên trong combobox (nếu có)
            if (!string.IsNullOrEmpty(maCB))
                cbGiangVien.SelectedValue = maCB;
            else
                cbGiangVien.SelectedIndex = -1;

            txtVaiTro.Text = vaiTro ?? string.Empty;

            if (tyLe != null && tyLe != DBNull.Value)
            {
                decimal val;
                if (decimal.TryParse(tyLe.ToString(), out val))
                    numTyLe.Value = val;
                else
                    numTyLe.Value = 0;
            }
            else
            {
                numTyLe.Value = 0;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maGT = txtMaGT.Text.Trim();
            if (string.IsNullOrWhiteSpace(maGT))
            {
                MessageBox.Show("Vui lòng chọn giáo trình cần xóa");
                return;
            }

            if (MessageBox.Show(
                $"Bạn có chắc muốn xóa giáo trình [{maGT}]?\n\n⚠ Toàn bộ tác giả & tiến độ sẽ bị xóa!",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using var conn = new SqlConnection(connStr);
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                new SqlCommand("DELETE FROM GiaoTrinh_TacGia WHERE MaGTrinh=@Ma", conn, tran)
                { Parameters = { new SqlParameter("@Ma", maGT) } }.ExecuteNonQuery();

                new SqlCommand("DELETE FROM GiaoTrinh_TienDo WHERE MaGTrinh=@Ma", conn, tran)
                { Parameters = { new SqlParameter("@Ma", maGT) } }.ExecuteNonQuery();

                new SqlCommand("DELETE FROM GiaoTrinh WHERE MaGTrinh=@Ma", conn, tran)
                { Parameters = { new SqlParameter("@Ma", maGT) } }.ExecuteNonQuery();

                tran.Commit();

                LoadGiaoTrinh();
                ClearForm();
                MessageBox.Show("✅ Đã xóa giáo trình");
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("❌ Lỗi: " + ex.Message);
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            string maGT = txtMaGT.Text.Trim();
            if (string.IsNullOrWhiteSpace(maGT))
            {
                MessageBox.Show("Vui lòng chọn giáo trình cần sửa");
                return;
            }

            if (cbCapDo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn cấp đào tạo");
                return;
            }

            decimal gio = decimal.TryParse(txtTongGio.Text.Trim(), out var g) ? g : 0;

            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand(@"
UPDATE GiaoTrinh SET
    TenGTrinh=@Ten,
    ChuyenNganh=@CN,
    CapDoDaoTao=@Cap,
    Keywords=@Key,
    TongGioKhoaHoc=@Gio
WHERE MaGTrinh=@Ma", conn);

            cmd.Parameters.AddWithValue("@Ma", maGT);
            cmd.Parameters.AddWithValue("@Ten", txtTenGT.Text.Trim());
            cmd.Parameters.AddWithValue("@CN", txtChuyenNganh.Text.Trim());
            cmd.Parameters.AddWithValue("@Cap", cbCapDo.SelectedValue.ToString()); // ✅ MÃ
            cmd.Parameters.AddWithValue("@Key", txtKeywords.Text.Trim());
            cmd.Parameters.AddWithValue("@Gio", gio);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiaoTrinh();
            MessageBox.Show("✅ Đã cập nhật giáo trình");
        }
        void ClearForm()
        {
            txtMaGT.Clear();
            txtTenGT.Clear();
            txtChuyenNganh.Clear();
            txtKeywords.Clear();
            txtTongGio.Text = "0";
            cbCapDo.SelectedIndex = -1;

            chkGiaoNV.Checked = chkBienSoan.Checked = chkThamDinh.Checked =
            chkGopY.Checked = chkSuaND.Checked = chkInAn.Checked = false;

            cbGiangVien.SelectedIndex = -1;
            txtVaiTro.Clear();
            numTyLe.Value = 0;
        }

    
        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            // Bỏ chọn mọi dòng trong dgv
            dgvGiaoTrinh.ClearSelection();

            // Xóa toàn bộ dữ liệu trên form
            ClearForm();

            // Đưa focus về Mã giáo trình để người dùng nhập mới
            txtMaGT.Focus();
        }
    }
}
