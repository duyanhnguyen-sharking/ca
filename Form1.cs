using Microsoft.Data.SqlClient;
using System.Data;

namespace LoginRegisterWinform
{
    public partial class FrmLoginRegister : Form
    {
        public FrmLoginRegister()
        {
            InitializeComponent();
        }     
        private void FrmLoginRegister_Load(object sender, EventArgs e)
        {

        }
        private void lblChuyenDangKy_Click_1(object sender, EventArgs e)
        {
            FrmDangKy frm = new FrmDangKy();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtTenDangNhap.Text = frm.TenDangNhap;
                txtMatKhau.Text = frm.MatKhau;
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            string username = txtTenDangNhap.Text.Trim();
            string passwordHash = MaHoaMatKhau.HashPassword(txtMatKhau.Text);

            string sql = @"SELECT 1
                   FROM DangNhap
                   WHERE TenDangNhap = @user 
                   AND MatKhau = @pass";

            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
                       Database=NigeriaBasketballAssociation;
                       Trusted_Connection=True;
                       TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@user", SqlDbType.VarChar, 100).Value = username;
                cmd.Parameters.Add("@pass", SqlDbType.VarChar, 255).Value = passwordHash;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    MessageBox.Show("Đăng nhập thành công!");

                    // Mở trang chủ
                    FrmTrangChu frm = new FrmTrangChu();

                    // Khi đóng trang chủ thì đóng luôn form đăng nhập -> thoát app
                    frm.FormClosed += (s, args) => this.Close();

                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();

                    // Ẩn form đăng nhập
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
            }
        }
        private void lblHienMatKhauLogin_Click(object sender, EventArgs e)
        {
            if (txtMatKhau.PasswordChar == '*')
            {
                txtMatKhau.PasswordChar = '\0';
                lblHienMatKhau.Text = "Ẩn";
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
                lblHienMatKhau.Text = "Hiện";
            }
        }
    }
}
