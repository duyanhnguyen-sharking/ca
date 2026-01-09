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
    public partial class DeTaiNCKH : Form
    {
        string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        public DeTaiNCKH()
        {
            InitializeComponent();
        }
        void LoadChuNhiem()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MaCB, HoTen FROM GiangVien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbChuNhiem.DataSource = dt;
            cbChuNhiem.DisplayMember = "HoTen";
            cbChuNhiem.ValueMember = "MaCB";
            cbChuNhiem.SelectedIndex = -1;
        }
        void LoadCapNhiemVu()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MaCapNhiemVu, TenCapNhiemVu FROM CapNhiemVu", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbCapNhiemVu.DataSource = dt;
            cbCapNhiemVu.DisplayMember = "TenCapNhiemVu";
            cbCapNhiemVu.ValueMember = "MaCapNhiemVu";
            cbCapNhiemVu.SelectedIndex = -1;
        }

        void LoadDeTai()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM DeTaiNCKH", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDeTai.AutoGenerateColumns = false;
            dgvDeTai.DataSource = dt;
        }

        private void DeTaiNCKH_Load(object sender, EventArgs e)
        {
            LoadChuNhiem();
            LoadDeTai();
            LoadCapNhiemVu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cbChuNhiem.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn chủ nhiệm đề tài");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM DeTaiNCKH WHERE MaDT=@Ma", conn);
            check.Parameters.AddWithValue("@Ma", txtMaDT.Text);

            if ((int)check.ExecuteScalar() > 0)
            {
                MessageBox.Show("Mã đề tài đã tồn tại");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
INSERT INTO DeTaiNCKH
(MaDT, TenDeTai, DonViChuTri, ThangDangKy, NamDangKy,
 CapNhiemVu, ThoiGianThucHien, SoQuyetDinh, TongGioKhoaHoc, ChuNhiemDT)
VALUES
(@Ma,@Ten,@DV,@Thang,@Nam,@Cap,@TG,@So,@Gio,@CN)", conn);

            cmd.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenDeTai.Text);
            cmd.Parameters.AddWithValue("@Thang", numThang.Value);
            cmd.Parameters.AddWithValue("@Nam", numNam.Value);
            cmd.Parameters.AddWithValue("@TG", numThoiGian.Value);
            cmd.Parameters.AddWithValue("@CN", cbChuNhiem.SelectedValue);
            cmd.Parameters.AddWithValue("@DV",
    string.IsNullOrWhiteSpace(txtDonVi.Text) ? (object)DBNull.Value : txtDonVi.Text);

            cmd.Parameters.AddWithValue("@Cap",
    cbCapNhiemVu.SelectedValue == null ? (object)DBNull.Value : cbCapNhiemVu.SelectedValue);


            cmd.Parameters.AddWithValue("@So",
                string.IsNullOrWhiteSpace(txtSoQD.Text) ? (object)DBNull.Value : txtSoQD.Text);

            cmd.Parameters.AddWithValue("@Gio",
                string.IsNullOrWhiteSpace(txtTongGio.Text) ? (object)DBNull.Value : decimal.Parse(txtTongGio.Text));

            cmd.ExecuteNonQuery();

            LoadDeTai();
            MessageBox.Show("Đã thêm đề tài");
        }

        private void dgvDeTai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var rowView = dgvDeTai.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (rowView == null) return;

            txtMaDT.Text = rowView["MaDT"]?.ToString() ?? "";
            txtTenDeTai.Text = rowView["TenDeTai"]?.ToString() ?? "";
            txtDonVi.Text = rowView["DonViChuTri"] == DBNull.Value ? "" : rowView["DonViChuTri"].ToString();
            if (rowView["CapNhiemVu"] == DBNull.Value)
                cbCapNhiemVu.SelectedIndex = -1;
            else
                cbCapNhiemVu.SelectedValue = rowView["CapNhiemVu"].ToString(); txtSoQD.Text = rowView["SoQuyetDinh"] == DBNull.Value ? "" : rowView["SoQuyetDinh"].ToString();
            txtTongGio.Text = rowView["TongGioKhoaHoc"] == DBNull.Value ? "" : rowView["TongGioKhoaHoc"].ToString();

            // NumericUpDown: không cho null => default
            numThang.Value = rowView["ThangDangKy"] == DBNull.Value ? 1 : Convert.ToDecimal(rowView["ThangDangKy"]);
            numNam.Value = rowView["NamDangKy"] == DBNull.Value ? DateTime.Now.Year : Convert.ToDecimal(rowView["NamDangKy"]);
            numThoiGian.Value = rowView["ThoiGianThucHien"] == DBNull.Value ? 1 : Convert.ToDecimal(rowView["ThoiGianThucHien"]);

            // ComboBox Chủ nhiệm
            if (rowView["ChuNhiemDT"] == DBNull.Value)
                cbChuNhiem.SelectedIndex = -1;
            else
                cbChuNhiem.SelectedValue = rowView["ChuNhiemDT"].ToString();

            txtMaDT.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaDT.Text == "") return;

            if (MessageBox.Show("Xóa đề tài này?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd1 = new SqlCommand(
                "DELETE FROM ThanhVienDeTai WHERE MaDT=@Ma", conn);
            cmd1.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand(
                "DELETE FROM DeTaiNCKH WHERE MaDT=@Ma", conn);
            cmd2.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd2.ExecuteNonQuery();

            LoadDeTai();
            btnHuy.PerformClick();

            MessageBox.Show("Đã xóa");
        }
   
        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMaDT.Clear();
            txtTenDeTai.Clear();
            txtDonVi.Clear();
            txtSoQD.Clear();
            txtTongGio.Clear();

            // ComboBox: clear cả SelectedIndex lẫn Text
            cbChuNhiem.SelectedIndex = -1;
            cbChuNhiem.Text = "";

            cbCapNhiemVu.SelectedIndex = -1;
            cbCapNhiemVu.Text = "";
            // NumericUpDown: reset về Minimum
            numThang.Value = numThang.Minimum;
            numNam.Value = numNam.Minimum;           // hoặc DateTime.Now.Year nếu bạn muốn mặc định năm hiện tại
            numThoiGian.Value = numThoiGian.Minimum;

            // Mở khóa mã đề tài để thêm mới
            txtMaDT.Enabled = true;
            // hoặc nếu bạn dùng ReadOnly:
            // txtMaDT.ReadOnly = false;

            dgvDeTai.ClearSelection();
            txtMaDT.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDT.Text))
            {
                MessageBox.Show("Chưa chọn đề tài để cập nhật");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
UPDATE DeTaiNCKH SET
    TenDeTai = @Ten,
    DonViChuTri = @DV,
    ThangDangKy = @Thang,
    NamDangKy = @Nam,
    CapNhiemVu = @Cap,
    ThoiGianThucHien = @TG,
    SoQuyetDinh = @So,
    TongGioKhoaHoc = @Gio,
    ChuNhiemDT = @CN
WHERE MaDT = @Ma";

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Ma", txtMaDT.Text);
            cmd.Parameters.AddWithValue("@Ten", txtTenDeTai.Text);

            cmd.Parameters.AddWithValue("@DV",
                string.IsNullOrWhiteSpace(txtDonVi.Text) ? (object)DBNull.Value : txtDonVi.Text);

            cmd.Parameters.AddWithValue("@Thang", numThang.Value);
            cmd.Parameters.AddWithValue("@Nam", numNam.Value);

            cmd.Parameters.AddWithValue("@Cap",
                string.IsNullOrWhiteSpace(cbCapNhiemVu.Text) ? (object)DBNull.Value : cbCapNhiemVu.Text);

            cmd.Parameters.AddWithValue("@TG", numThoiGian.Value);

            cmd.Parameters.AddWithValue("@So",
                string.IsNullOrWhiteSpace(txtSoQD.Text) ? (object)DBNull.Value : txtSoQD.Text);

            cmd.Parameters.AddWithValue("@Gio",
                string.IsNullOrWhiteSpace(txtTongGio.Text) ? (object)DBNull.Value : decimal.Parse(txtTongGio.Text));

            cmd.Parameters.AddWithValue("@CN", cbChuNhiem.SelectedValue);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadDeTai();
            MessageBox.Show("Đã cập nhật đề tài");
        }
    }
}
