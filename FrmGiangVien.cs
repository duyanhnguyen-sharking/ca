using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;



namespace LoginRegisterWinform
{
    public partial class FrmGiangVien : Form
    {
        string connStr =
@"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";

        public FrmGiangVien()
        {
            InitializeComponent();

        }
        void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM GiangVien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvGiangVien.AutoGenerateColumns = false;
            dgvGiangVien.DataSource = dt;

            dgvGiangVien.ClearSelection();
        }
        void LoadComboBox(string sql, ComboBox cb, string display, string value)
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cb.DataSource = dt;
            cb.DisplayMember = display;
            cb.ValueMember = value;
            cb.SelectedIndex = -1;
        }

        private void FrmGiangVien_Load(object sender, EventArgs e)
        {
            LoadGiangVien();
            LoadComboBox("SELECT MaTD, TenTD FROM TrinhDoChuyenMon", cbTrinhDoCM, "TenTD", "MaTD");
            LoadComboBox("SELECT MaLLCT, TenLLCT FROM TrinhDoLLCT", cbTrinhDoLLCT, "TenLLCT", "MaLLCT");
            LoadComboBox("SELECT MaCapBac, TenCapBac FROM CapBac", cbCapBac, "TenCapBac", "MaCapBac");
            LoadComboBox("SELECT MaChucVu, TenChucVu FROM ChucVu", cbChucVu, "TenChucVu", "MaChucVu");
            LoadComboBox("SELECT MaHocHam, TenHocHam FROM HocHam", cbHocHam, "TenHocHam", "MaHocHam");
            LoadComboBox("SELECT MaHocVi, TenHocVi FROM HocVi", cbHocVi, "TenHocVi", "MaHocVi");

            cbGioiTinh.Items.AddRange(new[] { "Nam", "Nữ" });

        }

        private void dgvGiangVien_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvGiangVien.Rows[e.RowIndex];

            txtMaCB_View.Text = r.Cells["colMaCB"].Value?.ToString();
            txtHoTen_View.Text = r.Cells["colHoTen"].Value?.ToString();
            txtSDT_View.Text = r.Cells["colSDT"].Value?.ToString();
            txtGioiTinh_View.Text = r.Cells["colGioiTinh"].Value?.ToString();

            txtNgaySinh_View.Text =
                r.Cells["colNgaySinh"].Value == DBNull.Value ? "" :
                Convert.ToDateTime(r.Cells["colNgaySinh"].Value).ToString("dd/MM/yyyy");

            txtDonVi_View.Text = r.Cells["colDonVi"].Value?.ToString();
            txtChucVu_View.Text = r.Cells["colChucVu"].Value?.ToString();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlCommand cmd = new SqlCommand(@"
UPDATE GiangVien SET
HoTen=@Ten, GioiTinh=@GT, NgaySinh=@NS, QueQuan=@QQ,
DanToc=@DT, TonGiao=@TG, SDT=@SDT,
TrinhDoChuyenMon=@CM, TrinhDoLLCT=@LL,
DonViCongTac=@DV, ChucVu=@CV, CapBac=@CB,
HeSoLuong=@HSL, ChucDanh=@CD, HocHam=@HH,
HocVi=@HV, LinhVucChuyenMon=@LV,
NamGanNhatDayGioi=@Nam
WHERE MaCB=@Ma", conn);

            BindParams(cmd);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiangVien();
            MessageBox.Show("Đã cập nhật");
        }
        private void dgvGiangVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGiangVien.CurrentRow == null) return;

            DataGridViewRow r = dgvGiangVien.CurrentRow;

            txtMaCB_View.Text = r.Cells["colMaCB"].Value?.ToString();
            txtHoTen_View.Text = r.Cells["colHoTen"].Value?.ToString();
            txtGioiTinh_View.Text = r.Cells["colGioiTinh"].Value?.ToString();
            txtQueQuan_View.Text = r.Cells["colQueQuan"].Value?.ToString();
            txtDanToc_View.Text = r.Cells["colDanToc"].Value?.ToString();
            txtTonGiao_View.Text = r.Cells["colTonGiao"].Value?.ToString();
            txtSDT_View.Text = r.Cells["colSDT"].Value?.ToString();
            txtTrinhDoCM_View.Text = r.Cells["colTrinhDoCM"].Value?.ToString();
            txtTrinhDoLLCT_View.Text = r.Cells["colTrinhDoLLCT"].Value?.ToString();
            txtDonVi_View.Text = r.Cells["colDonVi"].Value?.ToString();
            txtChucVu_View.Text = r.Cells["colChucVu"].Value?.ToString();
            txtCapBac_View.Text = r.Cells["colCapBac"].Value?.ToString();
            txtHeSoLuong_View.Text = r.Cells["colHeSoLuong"].Value?.ToString();
            txtChucDanh_View.Text = r.Cells["colChucDanh"].Value?.ToString();
            txtHocHam_View.Text = r.Cells["colHocHam"].Value?.ToString();
            txtHocVi_View.Text = r.Cells["colHocVi"].Value?.ToString();
            txtLinhVuc_View.Text = r.Cells["colLinhVuc"].Value?.ToString();
            txtNamDayGioi_View.Text = r.Cells["colNamDayGioi"].Value?.ToString();
            txtNgaySinh_View.Text =
                r.Cells["colNgaySinh"].Value == DBNull.Value ? "" :
                Convert.ToDateTime(r.Cells["colNgaySinh"].Value).ToString("dd/MM/yyyy");
            
            
            txtMaCB.Text = txtMaCB_View.Text;
            txtHoTen.Text = txtHoTen_View.Text;
            cbGioiTinh.Text = txtGioiTinh_View.Text;
            txtSDT.Text = txtSDT_View.Text;
            txtQueQuan.Text = txtQueQuan_View.Text;
            txtDanToc.Text = txtDanToc_View.Text;
            txtTonGiao.Text = txtTonGiao_View.Text;
            txtDonVi.Text = txtDonVi_View.Text;
            cbChucVu.Text = txtChucVu_View.Text;
            cbCapBac.Text = txtCapBac_View.Text;
            txtHeSoLuong.Text = txtHeSoLuong_View.Text;
            txtChucDanh.Text = txtChucDanh_View.Text;
            cbHocHam.Text = txtHocHam_View.Text;
            cbHocVi.Text = txtHocVi_View.Text;
            txtLinhVuc.Text = txtLinhVuc_View.Text;
            cbTrinhDoCM.Text = txtTrinhDoCM_View.Text;
            cbTrinhDoLLCT.Text = txtTrinhDoLLCT_View.Text;

            numNamDayGioi.Value =
                int.TryParse(txtNamDayGioi_View.Text, out int n) ? n : 0;

            if (r.Cells["colNgaySinh"].Value == DBNull.Value)
                dtpNgaySinh.Checked = false;
            else
            {
                dtpNgaySinh.Checked = true;
                dtpNgaySinh.Value =
                    Convert.ToDateTime(r.Cells["colNgaySinh"].Value);
            }
            cbGioiTinh.Text = r.Cells["colGioiTinh"].Value?.ToString();

            cbTrinhDoCM.SelectedValue =
                r.Cells["colTrinhDoCM"].Value ?? DBNull.Value;

            cbTrinhDoLLCT.SelectedValue =
                r.Cells["colTrinhDoLLCT"].Value ?? DBNull.Value;

            cbCapBac.SelectedValue =
                r.Cells["colCapBac"].Value ?? DBNull.Value;

            cbChucVu.SelectedValue =
                r.Cells["colChucVu"].Value ?? DBNull.Value;

            cbHocHam.SelectedValue =
                r.Cells["colHocHam"].Value ?? DBNull.Value;

            cbHocVi.SelectedValue =
                r.Cells["colHocVi"].Value ?? DBNull.Value;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);
            SqlCommand cmd = new SqlCommand(@"
INSERT INTO GiangVien VALUES
(@Ma,@Ten,@GT,@NS,@QQ,@DT,@TG,@SDT,
 @CM,@LL,@DV,@CV,@CB,@HSL,@CD,@HH,@HV,@LV,@Nam)", conn);

            BindParams(cmd);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiangVien();
            MessageBox.Show("Đã thêm giảng viên");
        }
        void BindParams(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@Ma", txtMaCB.Text.Trim());
            cmd.Parameters.AddWithValue("@Ten", txtHoTen.Text.Trim());
            cmd.Parameters.AddWithValue("@GT", cbGioiTinh.Text);

            cmd.Parameters.Add("@NS", SqlDbType.Date).Value =
                dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : DBNull.Value;

            cmd.Parameters.AddWithValue("@QQ", txtQueQuan.Text.Trim());
            cmd.Parameters.AddWithValue("@DT", txtDanToc.Text.Trim());
            cmd.Parameters.AddWithValue("@TG", txtTonGiao.Text.Trim());
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());

            cmd.Parameters.AddWithValue("@CM",
                cbTrinhDoCM.SelectedValue ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@LL",
                cbTrinhDoLLCT.SelectedValue ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@DV", txtDonVi.Text.Trim());

            cmd.Parameters.AddWithValue("@CV",
                cbChucVu.SelectedValue ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@CB",
                cbCapBac.SelectedValue ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@HSL",
                decimal.TryParse(txtHeSoLuong.Text, out decimal hsl) ? hsl : 0);

            cmd.Parameters.AddWithValue("@CD", txtChucDanh.Text.Trim());

            cmd.Parameters.AddWithValue("@HH",
                cbHocHam.SelectedValue ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@HV",
                cbHocVi.SelectedValue ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@LV", txtLinhVuc.Text.Trim());
            cmd.Parameters.AddWithValue("@Nam", (int)numNamDayGioi.Value);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvGiangVien.CurrentRow == null) return;

            string ma = dgvGiangVien.CurrentRow.Cells["colMaCB"].Value.ToString();

            using SqlConnection conn = new SqlConnection(connStr);
            SqlCommand cmd = new SqlCommand(
                "DELETE FROM GiangVien WHERE MaCB=@Ma", conn);

            cmd.Parameters.AddWithValue("@Ma", ma);

            conn.Open();
            cmd.ExecuteNonQuery();

            LoadGiangVien();
        }
        void ClearEditPanel()
        {
            txtMaCB.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtQueQuan.Clear();
            txtDanToc.Clear();
            txtTonGiao.Clear();
            txtDonVi.Clear();
            txtHeSoLuong.Clear();
            txtChucDanh.Clear();
            txtLinhVuc.Clear();

            cbGioiTinh.SelectedIndex = -1;
            cbTrinhDoCM.SelectedIndex = -1;
            cbTrinhDoLLCT.SelectedIndex = -1;
            cbCapBac.SelectedIndex = -1;
            cbChucVu.SelectedIndex = -1;
            cbHocHam.SelectedIndex = -1;
            cbHocVi.SelectedIndex = -1;

            numNamDayGioi.Value = 0;
            dtpNgaySinh.Checked = false;
        }
        void ClearViewPanel()
        {
            txtMaCB_View.Clear();
            txtHoTen_View.Clear();
            txtGioiTinh_View.Clear();
            txtSDT_View.Clear();
            txtQueQuan_View.Clear();
            txtDanToc_View.Clear();
            txtTonGiao_View.Clear();
            txtDonVi_View.Clear();
            txtChucVu_View.Clear();
            txtCapBac_View.Clear();
            txtHeSoLuong_View.Clear();
            txtChucDanh_View.Clear();
            txtHocHam_View.Clear();
            txtHocVi_View.Clear();
            txtLinhVuc_View.Clear();
            txtNamDayGioi_View.Clear();
            txtNgaySinh_View.Clear();
            txtTrinhDoCM_View.Clear();
            txtTrinhDoLLCT_View.Clear();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            dgvGiangVien.ClearSelection();
            dgvGiangVien.CurrentCell = null;
            ClearEditPanel();
            ClearViewPanel();
            txtMaCB.Focus();
        }
    }
}
