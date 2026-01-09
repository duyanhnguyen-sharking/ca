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
    public partial class FrmSangChe : Form
    {

        public FrmSangChe()
        {
            InitializeComponent();
        }
        string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        bool isEditMode = false;

        private void cboTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTinhTrang.Text == "Chấp nhận")
            {
                pnlVanBang.Visible = true;
            }
            else
            {
                pnlVanBang.Visible = false;
                ClearVanBang();
            }
        }
        void LoadTinhTrang()
        {
            cbTinhTrang.Items.Clear();
            cbTinhTrang.Items.Add("Chờ duyệt");
            cbTinhTrang.Items.Add("Chấp nhận");
            cbTinhTrang.Items.Add("Từ chối");
            cbTinhTrang.SelectedIndex = 0;
        }
        void LoadSangChe()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM SangChe", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDanhSachSangChe.DataSource = dt;

        }
        void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            using SqlDataAdapter da = new SqlDataAdapter("SELECT MaCB, HoTen FROM GiangVien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbGiangVien.DataSource = dt;
            cbGiangVien.DisplayMember = "HoTen";
            cbGiangVien.ValueMember = "MaCB";
            cbGiangVien.SelectedIndex = -1;
        }




        private void FrmSangChe_Load(object sender, EventArgs e)
        {
            LoadTinhTrang();
            LoadGiangVien();

            // DateTimePicker văn bằng nên bật checkbox để clear kiểu "không có ngày"
            dtNgayCap.ShowCheckBox = true;
            dtNgayCongBo.ShowCheckBox = true;
            dtBatDau.ShowCheckBox = true;
            dtKetThuc.ShowCheckBox = true;

            LoadDanhSachSangChe();
            ClearAll();
        }       
        void FillFormFromRow(DataGridViewRow r)
        {
            if (r.DataBoundItem is not DataRowView drv) return;

            isEditMode = true;
            txtMaSC.Enabled = false;

            // Thông tin sáng chế
            txtMaSC.Text = drv["MaSC"]?.ToString();
            txtTenSC.Text = drv["TenSangChe"]?.ToString();
            txtSoDon.Text = drv["SoDonDangKy"]?.ToString();
            txtCoQuanNop.Text = drv["CoQuanNop"]?.ToString();

            if (drv["NgayNop"] != DBNull.Value)
                dtNgayNop.Value = Convert.ToDateTime(drv["NgayNop"]);

            cbTinhTrang.Text = drv["TinhTrang"]?.ToString();

            bool chapNhan = cbTinhTrang.Text.Trim() == "Chấp nhận";
            pnlVanBang.Visible = chapNhan;

            if (chapNhan)
                LoadVanBangFromDataRow(drv);
            else
                ClearVanBang();
        }


        private void dgvSangChe_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        void LoadTacGiaSangChe()
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                dgvTacGia.DataSource = null;
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT tg.MaCB, gv.HoTen, tg.VaiTro
              FROM SangChe_TacGia tg
              JOIN GiangVien gv ON tg.MaCB = gv.MaCB
              WHERE tg.MaSC = @Ma", conn);

            da.SelectCommand.Parameters.AddWithValue("@Ma", txtMaSC.Text.Trim());

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvTacGia.DataSource = dt;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                MessageBox.Show("Chưa chọn sáng chế");
                return;
            }

            if (cbGiangVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn giảng viên");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"INSERT INTO SangChe_TacGia (MaSC, MaCB, VaiTro)
                           VALUES (@SC, @CB, @VT)";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SC", txtMaSC.Text.Trim());
            cmd.Parameters.AddWithValue("@CB", cbGiangVien.SelectedValue);
            cmd.Parameters.AddWithValue("@VT", txtVaiTro.Text.Trim());

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadTacGiaSangChe();
            MessageBox.Show("Đã thêm tác giả");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                MessageBox.Show("Chưa chọn sáng chế");
                return;
            }

            if (MessageBox.Show("Xóa sáng chế này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            // ❗ XÓA CON TRƯỚC
            SqlCommand cmd1 = new SqlCommand(
                "DELETE FROM SangChe_TacGia WHERE MaSC=@Ma", conn);
            cmd1.Parameters.AddWithValue("@Ma", txtMaSC.Text);
            cmd1.ExecuteNonQuery();

            // ❗ XÓA CHA
            SqlCommand cmd2 = new SqlCommand(
                "DELETE FROM SangChe WHERE MaSC=@Ma", conn);
            cmd2.Parameters.AddWithValue("@Ma", txtMaSC.Text);
            cmd2.ExecuteNonQuery();

            LoadSangChe();
            MessageBox.Show("Đã xóa");
        }
        void LoadDanhSachSangChe()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            // SELECT * để nếu bạn có thêm cột SoVanBang / ngày văn bằng thì dgv vẫn nhận được
            using SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SangChe", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDanhSachSangChe.AutoGenerateColumns = false; // bạn đang dùng cột thiết kế sẵn
            dgvDanhSachSangChe.DataSource = dt;
        }

        private void btnThem2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text) || string.IsNullOrWhiteSpace(txtTenSC.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã SC và Tên sáng chế!");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            // Check trùng mã
            using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM SangChe WHERE MaSC=@Ma", conn))
            {
                check.Parameters.AddWithValue("@Ma", txtMaSC.Text.Trim());
                int exists = Convert.ToInt32(check.ExecuteScalar());
                if (exists > 0)
                {
                    MessageBox.Show("Mã sáng chế đã tồn tại!");
                    return;
                }
            }

            // Insert - có văn bằng thì lưu ngày, không thì để null
            string sql = @"
INSERT INTO SangChe (
    MaSC, TenSangChe, SoDonDangKy, CoQuanNop, NgayNop, TinhTrang,
    SoVanBang, NgayCap, NgayCongBo, NgayBatDau, NgayKetThuc
)
VALUES (
    @Ma, @Ten, @So, @CQ, @Ngay, @TT,
    @SoVanBang, @NgayCap, @NgayCongBo, @BatDau, @KetThuc
)";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            BindParamsSangChe(cmd);

            cmd.ExecuteNonQuery();

            LoadDanhSachSangChe();
            SelectRowByMa(txtMaSC.Text.Trim());

            MessageBox.Show("Đã thêm sáng chế");
        }
        void LoadVanBangFromDataRow(DataRowView drv)
        {
            // Số văn bằng
            txtSoVanBang.Text = drv["SoVanBang"] == DBNull.Value
                ? ""
                : drv["SoVanBang"].ToString();

            // Ngày cấp
            if (drv["NgayCap"] != DBNull.Value)
            {
                dtNgayCap.ShowCheckBox = true;
                dtNgayCap.Checked = true;
                dtNgayCap.Value = (DateTime)drv["NgayCap"];
            }
            else dtNgayCap.Checked = false;

            // Ngày công bố
            if (drv["NgayCongBo"] != DBNull.Value)
            {
                dtNgayCongBo.ShowCheckBox = true;
                dtNgayCongBo.Checked = true;
                dtNgayCongBo.Value = (DateTime)drv["NgayCongBo"];
            }
            else dtNgayCongBo.Checked = false;

            // Hiệu lực từ
            if (drv["NgayBatDau"] != DBNull.Value)
            {
                dtBatDau.ShowCheckBox = true;
                dtBatDau.Checked = true;
                dtBatDau.Value = (DateTime)drv["NgayBatDau"];
            }
            else dtBatDau.Checked = false;

            // Hiệu lực đến
            if (drv["NgayKetThuc"] != DBNull.Value)
            {
                dtKetThuc.ShowCheckBox = true;
                dtKetThuc.Checked = true;
                dtKetThuc.Value = (DateTime)drv["NgayKetThuc"];
            }
            else dtKetThuc.Checked = false;
        }

        void BindParamsSangChe(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@Ma", txtMaSC.Text.Trim());
            cmd.Parameters.AddWithValue("@Ten", txtTenSC.Text.Trim());
            cmd.Parameters.AddWithValue("@So",
                string.IsNullOrWhiteSpace(txtSoDon.Text)
                    ? (object)DBNull.Value
                    : txtSoDon.Text.Trim());

            cmd.Parameters.AddWithValue("@CQ",
                string.IsNullOrWhiteSpace(txtCoQuanNop.Text)
                    ? (object)DBNull.Value
                    : txtCoQuanNop.Text.Trim());

            cmd.Parameters.AddWithValue("@Ngay", dtNgayNop.Value.Date);
            cmd.Parameters.AddWithValue("@TT", cbTinhTrang.Text.Trim());

            bool chapNhan = cbTinhTrang.Text.Trim() == "Chấp nhận";

            // ⭐ THÊM ĐOẠN NÀY
            cmd.Parameters.AddWithValue("@SoVanBang",
                chapNhan && !string.IsNullOrWhiteSpace(txtSoVanBang.Text)
                    ? txtSoVanBang.Text.Trim()
                    : (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@NgayCap",
                chapNhan && dtNgayCap.Checked ? dtNgayCap.Value.Date : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@NgayCongBo",
                chapNhan && dtNgayCongBo.Checked ? dtNgayCongBo.Value.Date : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@BatDau",
                chapNhan && dtBatDau.Checked ? dtBatDau.Value.Date : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@KetThuc",
                chapNhan && dtKetThuc.Checked ? dtKetThuc.Value.Date : (object)DBNull.Value);
        }
        void SelectRowByMa(string ma)
        {
            foreach (DataGridViewRow row in dgvDanhSachSangChe.Rows)
            {
                if (row.IsNewRow) continue;
                var val = row.Cells["colMaSC"].Value?.ToString();
                if (string.Equals(val, ma, StringComparison.OrdinalIgnoreCase))
                {
                    dgvDanhSachSangChe.ClearSelection();
                    row.Selected = true;
                    dgvDanhSachSangChe.CurrentCell = row.Cells[0];

                    FillFormFromRow(row);
                    LoadTacGiaSangChe();
                    return;
                }
            }
        }
        void ClearVanBang()
        {
            txtSoVanBang.Clear();

            if (dtNgayCap.ShowCheckBox) dtNgayCap.Checked = false;
            if (dtNgayCongBo.ShowCheckBox) dtNgayCongBo.Checked = false;
            if (dtBatDau.ShowCheckBox) dtBatDau.Checked = false;
            if (dtKetThuc.ShowCheckBox) dtKetThuc.Checked = false;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSC.Text))
            {
                MessageBox.Show("Chưa chọn sáng chế");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string sql = @"
UPDATE SangChe SET
    TenSangChe = @Ten,
    SoDonDangKy = @So,
    CoQuanNop = @CQ,
    NgayNop = @Ngay,
    TinhTrang = @TT,
    SoVanBang = @SoVanBang,
    NgayCap = @NgayCap,
    NgayCongBo = @NgayCongBo,
    NgayBatDau = @BatDau,
    NgayKetThuc = @KetThuc
WHERE MaSC = @Ma";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            BindParamsSangChe(cmd);   // ✅ luôn lấy từ txtCoQuanNop

            cmd.ExecuteNonQuery();
            LoadDanhSachSangChe();
            MessageBox.Show("Đã cập nhật");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnXoa2_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachSangChe.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sáng chế cần xóa");
                return;
            }

            string maSC = dgvDanhSachSangChe.CurrentRow
                            .Cells["colMaSC"].Value.ToString();

            if (MessageBox.Show("Xóa sáng chế này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();
            SqlCommand cmd1 = new SqlCommand(
                "DELETE FROM SangChe_TacGia WHERE MaSC=@Ma", conn);
            cmd1.Parameters.AddWithValue("@Ma", maSC);
            cmd1.ExecuteNonQuery();
            SqlCommand cmd2 = new SqlCommand(
                "DELETE FROM SangChe WHERE MaSC=@Ma", conn);
            cmd2.Parameters.AddWithValue("@Ma", maSC);
            cmd2.ExecuteNonQuery();

            LoadDanhSachSangChe();
            MessageBox.Show("Đã xóa sáng chế");
        }


        private void btnQuaylai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }        
        private void dgvDanhSachSangChe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = dgvDanhSachSangChe.Rows[e.RowIndex];
            FillFormFromRow(r);
            LoadTacGiaSangChe();
        }
        void ClearAll()
        {
            isEditMode = false;

            // Cho nhập mã lại
            txtMaSC.Enabled = true;

            // Clear thông tin sáng chế
            txtMaSC.Clear();
            txtTenSC.Clear();
            txtSoDon.Clear();
            txtCoQuanNop.Clear();

            // Ngày nộp
            dtNgayNop.Value = DateTime.Now;

            // Tình trạng
            if (cbTinhTrang.Items.Count > 0)
                cbTinhTrang.SelectedIndex = 0;
            else
                cbTinhTrang.Text = "";

            // Clear tác giả
            cbGiangVien.SelectedIndex = -1;
            txtVaiTro.Clear();
            dgvTacGia.DataSource = null;

            // Ẩn + clear văn bằng
            pnlVanBang.Visible = false;
            ClearVanBang();

            // Bỏ chọn dgv sáng chế (bên phải)
            dgvDanhSachSangChe.ClearSelection();
            dgvDanhSachSangChe.CurrentCell = null;

            txtMaSC.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearAll();

        }
    }

}

