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
    public partial class FrmDangKy : Form
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }

        public FrmDangKy()
        {
            InitializeComponent();
        }
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhapDK.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhauDK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            string username = txtTenDangNhapDK.Text.Trim();
            string passwordHash = MaHoaMatKhau.HashPassword(txtMatKhauDK.Text);

            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
                       Database=NigeriaBasketballAssociation;
                       Trusted_Connection=True;
                       TrustServerCertificate=True;";

            string sql = @"INSERT INTO DangNhap(TenDangNhap, MatKhau)
                   VALUES(@user, @pass)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", passwordHash);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đăng ký thành công!");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi đăng ký: " + ex.Message);
                    }
                }
            }
        }

        private void FrmDangKy_Load(object sender, EventArgs e)
        {
            
        }

        private void lblHienMatKhauDK_Click(object sender, EventArgs e)
        {
            if (txtMatKhauDK.PasswordChar == '*')
            {
                txtMatKhauDK.PasswordChar = '\0';
                lblHienMatKhauDK.Text = "Ẩn";
            }
            else
            {
                txtMatKhauDK.PasswordChar = '*';
                lblHienMatKhauDK.Text = "Hiện";
            }
        }
    }
}