using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing.Drawing2D;

namespace LoginRegisterWinform
{
    public partial class FrmChaoMung : Form
    {
        public FrmChaoMung()
        {
            InitializeComponent();

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void pnlLoginBox_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlLoginBox_Click(object sender, EventArgs e)
        {

        }
        private void FrmChaoMung_Load(object sender, EventArgs e)
        {

        }
        private void label10_Click_1(object sender, EventArgs e)
        {

        }
        private void lblDangNhap_Click(object sender, EventArgs e)
        {
            FrmLoginRegister frm = new FrmLoginRegister();
            frm.Show();
            this.Hide();
        }

        private void lblDangNhap_MouseEnter(object sender, EventArgs e)
        {
            lblDangNhap.ForeColor = Color.FromArgb(0, 100, 180);

        }

        private void lblDangNhap_MouseLeave(object sender, EventArgs e)
        {
            lblDangNhap.ForeColor = Color.FromArgb(0, 120, 215);
        }

        private void lblQuenMatKhau_Click(object sender, EventArgs e)
        {
           
        }
    }
}
