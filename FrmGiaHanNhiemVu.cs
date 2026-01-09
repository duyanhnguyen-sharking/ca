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
    public partial class FrmGiaHanNhiemVu : Form
    {
        string connStr =
        @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";
        int maNhiemVuHienTai = 0;

        public FrmGiaHanNhiemVu()
        {
            InitializeComponent();
        }
        void LoadNhiemVuQuaHan()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                SELECT nv.MaNhiemVu,
                       nv.MaDT,
                       nv.NoiDung  AS NoiDung
                FROM NhiemVuDeTai nv
                JOIN DeTaiNCKH dt ON nv.MaDT = dt.MaDT
                WHERE nv.TrangThai = N'Quá hạn'";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvNhiemVu.DataSource = dt;
          
        }
        private void FrmGiaHanNhiemVu_Load(object sender, EventArgs e)
        {
            LoadNhiemVuQuaHan();  // danh sách nhiệm vụ quá hạn
            dtpGiaHan.Value = DateTime.Today;
            dgvNhiemVu.CellClick += dgvNhiemVu_CellClick;
        }

        private void dgvNhiemVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvNhiemVu.Rows[e.RowIndex];

            // Lấy MaNhiemVu (ID) để lưu gia hạn
            maNhiemVuHienTai = Convert.ToInt32(r.Cells["colMaNhiemVu"].Value);
            //            ^^^^^^^^^^^^^^  dùng NAME của cột trong Designer

            // Hiển thị MÃ NHIỆM VỤ (MaDT) và NỘI DUNG
            txtMaNhiemVu.Text = r.Cells["MaDT"].Value?.ToString();     // nếu Name cột là MaDT
            txtNoiDung.Text = r.Cells["NoiDung"].Value?.ToString();  // nếu Name cột là NoiDung

            LoadLanGiaHanMoi();
            LoadLichSuGiaHan();

            txtLyDo.Clear();
            dtpGiaHan.Value = DateTime.Today;
        }
        void LoadLanGiaHanMoi()
        {
            if (maNhiemVuHienTai == 0)
            {
                txtLanGiaHan.Clear();
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(LanGiaHan),0) + 1
                  FROM GiaHanNhiemVu
                  WHERE MaNhiemVu = @Ma", conn);

            cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maNhiemVuHienTai;

            conn.Open();
            int lan = (int)cmd.ExecuteScalar();

            txtLanGiaHan.Text = lan.ToString(); 
        }
        void LoadLichSuGiaHan()
        {
            if (maNhiemVuHienTai == 0)
            {
                dgvLichSuGiaHan.DataSource = null;
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT LanGiaHan, LyDo, ThoiGianGiaHan
          FROM GiaHanNhiemVu
          WHERE MaNhiemVu = @Ma
          ORDER BY LanGiaHan", conn);

            da.SelectCommand.Parameters.Add("@Ma", SqlDbType.Int).Value = maNhiemVuHienTai;

            DataTable dt = new DataTable();
            da.Fill(dt);

            // CÁI QUAN TRỌNG: cho tự sinh cột theo DataTable
            dgvLichSuGiaHan.AutoGenerateColumns = true;
            dgvLichSuGiaHan.DataSource = dt;
        }

        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            if (maNhiemVuHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn một nhiệm vụ quá hạn bên trái.");
                return;
            }

            if (!int.TryParse(txtLanGiaHan.Text, out int lan))
            {
                MessageBox.Show("Lần gia hạn không hợp lệ.");
                return;
            }

            using SqlConnection conn = new SqlConnection(connStr);

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO GiaHanNhiemVu
                  (MaNhiemVu, LanGiaHan, LyDo, ThoiGianGiaHan)
                  VALUES (@Ma, @Lan, @LyDo, @TG)", conn);

            cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maNhiemVuHienTai;
            cmd.Parameters.Add("@Lan", SqlDbType.Int).Value = lan;
            cmd.Parameters.Add("@LyDo", SqlDbType.NVarChar).Value = txtLyDo.Text;
            cmd.Parameters.Add("@TG", SqlDbType.Date).Value = dtpGiaHan.Value.Date;

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Gia hạn thành công");

            LoadLanGiaHanMoi();
            LoadLichSuGiaHan();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            maNhiemVuHienTai = 0;
            txtMaNhiemVu.Clear();
            txtNoiDung.Clear();
            txtLanGiaHan.Clear();
            txtLyDo.Clear();
            dgvLichSuGiaHan.DataSource = null;

            LoadNhiemVuQuaHan();
        }
    }
}