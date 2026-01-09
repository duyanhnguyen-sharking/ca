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
    public partial class FrmThanhVienHoiDong : Form
    {
        private string _maHoiDong;
        string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        public FrmThanhVienHoiDong()
        {
            InitializeComponent();

        }
        public FrmThanhVienHoiDong(string maHoiDong) : this()
        {
            _maHoiDong = maHoiDong;
        }

        private void FrmThanhVienHoiDong_Load(object sender, EventArgs e)
        {
            dgvThanhVien.AutoGenerateColumns = false;
            dgvThanhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThanhVien.MultiSelect = false;



            LoadGiangVien();
            LoadThanhVien();
            cbChucdanh.SelectedIndex = 0;
            
        }
        public void LoadForHoiDong(string maHoiDong)
        {
            _maHoiDong = maHoiDong;
            LoadThanhVien();
        }
        private void LoadGiangVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = "SELECT MaCB, HoTen FROM GiangVien";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbMaCB.DataSource = dt;
            cbMaCB.DisplayMember = "HoTen";
            cbMaCB.ValueMember = "MaCB";
        }
        private void LoadThanhVien()
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                SELECT 
                    MaCB,
                    MaHoiDong,
                    ChucDanhHoiDong
                FROM ThanhVienHoiDong
                WHERE MaHoiDong = @MaHD
            ";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", _maHoiDong);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvThanhVien.DataSource = dt;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                INSERT INTO ThanhVienHoiDong(MaHoiDong, MaCB, ChucDanhHoiDong)
                VALUES (@MaHD, @MaCB, @ChucDanh)
            ";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", _maHoiDong);
            cmd.Parameters.AddWithValue("@MaCB", cbMaCB.SelectedValue);
            cmd.Parameters.AddWithValue("@ChucDanh", cbChucdanh.Text);

            conn.Open();
            try
            {
                cmd.ExecuteNonQuery();
                LoadThanhVien();
            }
            catch
            {
                MessageBox.Show("Giảng viên đã tồn tại trong hội đồng");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvThanhVien.CurrentRow == null) return;

            string maCB =
                dgvThanhVien.CurrentRow.Cells["colMaCB"].Value.ToString();

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                UPDATE ThanhVienHoiDong
                SET ChucDanhHoiDong = @ChucDanh
                WHERE MaHoiDong = @MaHD AND MaCB = @MaCB
            ";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", _maHoiDong);
            cmd.Parameters.AddWithValue("@MaCB", maCB);
            cmd.Parameters.AddWithValue("@ChucDanh", cbChucdanh.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            LoadThanhVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvThanhVien.CurrentRow == null) return;

            string maCB =
                dgvThanhVien.CurrentRow.Cells["colMaCB"].Value.ToString();

            using SqlConnection conn = new SqlConnection(connStr);

            string sql = @"
                DELETE FROM ThanhVienHoiDong
                WHERE MaHoiDong = @MaHD AND MaCB = @MaCB
            ";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", _maHoiDong);
            cmd.Parameters.AddWithValue("@MaCB", maCB);

            conn.Open();
            cmd.ExecuteNonQuery();
            LoadThanhVien();
        }
        public string SelectedMaHoiDong
        {
            get
            {
                if (dgvThanhVien.CurrentRow == null)
                    return null;

                var cell = dgvThanhVien.CurrentRow.Cells["colMaHD"];
                return cell?.Value?.ToString();
            }
        }

        public string SelectedMaCB
        {
            get
            {
                if (dgvThanhVien.CurrentRow == null)
                    return null;

                var cell = dgvThanhVien.CurrentRow.Cells["colMaCB"];
                return cell?.Value?.ToString();
            }
        }
    }
}
