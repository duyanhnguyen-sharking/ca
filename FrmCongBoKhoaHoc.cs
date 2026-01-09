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
    public partial class FrmCongBoKhoaHoc : Form
    {
        int? _selectedMaCBKH = null;
        string _currentLoaiFilter = null;   // "TC" hoặc "HN"
        DataTable dtTacGia = new DataTable();

        string connStr =
        @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
          Database=NigeriaBasketballAssociation;
          Trusted_Connection=True;
          TrustServerCertificate=True;";

        public FrmCongBoKhoaHoc()
        {
            InitializeComponent();
        }
        private void dgvCongBo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvCongBo.Rows[e.RowIndex];

            _selectedMaCBKH = Convert.ToInt32(r.Cells["colMaCBKH"].Value);

            txtTieuDe.Text = r.Cells["colTieuDe"].Value?.ToString();
            txtTuKhoa.Text = r.Cells["colTuKhoa"].Value?.ToString();
            txtLinhVuc.Text = r.Cells["colLinhVuc"].Value?.ToString();
            cbNgonNgu.Text = r.Cells["colNgonNgu"].Value?.ToString();

            if (r.Cells["colNam"].Value != DBNull.Value)
                numNam.Value = Convert.ToInt32(r.Cells["colNam"].Value);
            if (r.Cells["colGioKH"].Value != DBNull.Value)
                numGio.Value = Convert.ToDecimal(r.Cells["colGioKH"].Value);
            if (r.Cells["colNgayXB"].Value != DBNull.Value)
                dtNgayXB.Value = Convert.ToDateTime(r.Cells["colNgayXB"].Value);

            SetComboValue(cbLoai, r.Cells["colLoaiHinhMa"].Value);
            string loai = r.Cells["colLoaiHinhMa"].Value?.ToString();

            if (loai == "TC")
            {
                tabThongTin.SelectedTab = tabTapChi;
                txtTenTapChi.Text = r.Cells["colTenNguon"].Value?.ToString();
                txtISSN.Text = r.Cells["colISSN"].Value?.ToString();
                txtXepHang_TapChi.Text = r.Cells["colXepHang"].Value?.ToString();
                txtDoi_TapChi.Text = r.Cells["colDOI"].Value?.ToString();
            }
            else if (loai == "HN")
            {
                tabThongTin.SelectedTab = tabHoiNghi;
                txtTenHoiNghi.Text = r.Cells["colTenNguon"].Value?.ToString();
                txtISBN.Text = r.Cells["colISSN"].Value?.ToString();
                txtNhaXB.Text = r.Cells["colXepHang"].Value?.ToString();
                txtDOI_HoiNghi.Text = r.Cells["colDOI"].Value?.ToString();
                if (r.Cells["colNgayToChuc"].Value != DBNull.Value)
                    dtpNgayToChuc.Value = Convert.ToDateTime(r.Cells["colNgayToChuc"].Value);
            }
            if (loai == "TC")
                tabThongTin.SelectedTab = tabTapChi;
            else if (loai == "HN")
                tabThongTin.SelectedTab = tabHoiNghi;

            LoadTacGiaFromDb(_selectedMaCBKH.Value);
        }
        void LoadTacGiaFromDb(int maCBKH)
        {
            using var conn = new SqlConnection(connStr);
            string sql = @"
        SELECT 
            tg.MaCB,
            gv.HoTen,
            gv.DonViCongTac,
            gv.HocHam,
            gv.HocVi,
            tg.VaiTro,
            CAST(tg.TyLeDongGop AS INT) AS TyLeDongGop
        FROM CongBo_TacGia tg
        JOIN GiangVien gv ON tg.MaCB = gv.MaCB
        WHERE tg.MaCBKH = @Ma";
            using var da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@Ma", maCBKH);

            dtTacGia.Clear();
            da.Fill(dtTacGia);

            int tong = dtTacGia.AsEnumerable().Sum(r => r.Field<int>("TyLeDongGop"));
            lblTongTyLe.Text = tong.ToString();
        }
        void InitVaiTro()
        {
            cbVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVaiTro.Items.Clear();
            cbVaiTro.Items.Add("Tác giả");
            cbVaiTro.Items.Add("Đồng tác giả");
            cbVaiTro.SelectedIndex = 1;
        }

        void SaveTacGiaToDb(int maCBKH)
        {
            using var conn = new SqlConnection(connStr);
            conn.Open();

            using (var del = new SqlCommand("DELETE FROM CongBo_TacGia WHERE MaCBKH=@Ma", conn))
            {
                del.Parameters.AddWithValue("@Ma", maCBKH);
                del.ExecuteNonQuery();
            }

            foreach (DataRow r in dtTacGia.Rows)
            {
                using var ins = new SqlCommand(@"
            INSERT INTO CongBo_TacGia (MaCBKH, MaCB, TyLeDongGop, VaiTro)
            VALUES (@MaCBKH, @MaCB, @TyLe, @VaiTro)", conn);

                ins.Parameters.AddWithValue("@MaCBKH", maCBKH);
                ins.Parameters.AddWithValue("@MaCB", r["MaCB"].ToString());
                ins.Parameters.AddWithValue("@TyLe", Convert.ToDecimal(r["TyLeDongGop"]));
                ins.Parameters.AddWithValue("@VaiTro", r["VaiTro"]?.ToString() ?? "");
                ins.ExecuteNonQuery();
            }
        }

        void LoadCongBo(string loaiFilter = null)
        {
            using var conn = new SqlConnection(connStr);
            string sql = @"
        SELECT 
            cb.MaCBKH,
            cb.TieuDe,
            cb.LoaiHinh,
            lh.TenLoai   AS TenLoaiHinh,
            cb.LinhVuc,
            cb.NamCongBo,
            cb.TuKhoa,
            cb.NgonNgu,
            cb.NgayXuatBan,
            cb.GioKhoaHoc,
            hn.NgayToChuc,
            CASE WHEN cb.LoaiHinh = 'TC' THEN tc.XepHang ELSE hn.NhaXuatBan END AS XepHang_NXB,
            COALESCE(tc.DOI, hn.DOI) AS DOI,
            CASE WHEN cb.LoaiHinh = 'TC' THEN tc.TenTapChi ELSE hn.TenHoiNghi END AS TenNguon,
            CASE WHEN cb.LoaiHinh = 'TC' THEN tc.ISSN ELSE hn.ISBN END AS ISSN_ISBN
        FROM CongBoKhoaHoc cb
        JOIN LoaiHinhCongBo lh ON cb.LoaiHinh = lh.MaLoai
        LEFT JOIN TapChi tc ON cb.MaCBKH = tc.MaCBKH
        LEFT JOIN HoiNghi hn ON cb.MaCBKH = hn.MaCBKH
        WHERE 1=1";

            if (!string.IsNullOrEmpty(loaiFilter))
                sql += " AND cb.LoaiHinh = @LoaiHinh";

            sql += " ORDER BY cb.MaCBKH DESC";

            using var da = new SqlDataAdapter(sql, conn);
            if (!string.IsNullOrEmpty(loaiFilter))
                da.SelectCommand.Parameters.AddWithValue("@LoaiHinh", loaiFilter);

            var dt = new DataTable();
            da.Fill(dt);

            dgvCongBo.AutoGenerateColumns = false;
            dgvCongBo.DataSource = dt;
        }

        void SetComboValue(ComboBox cb, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                cb.SelectedIndex = -1;
                return;
            }
            var s = value.ToString();
            cb.SelectedIndex = string.IsNullOrWhiteSpace(s) ? -1 : cb.FindStringExact(s);
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. XÁC ĐỊNH LOẠI HÌNH THEO TAB
            string loai;

            if (tabThongTin.SelectedTab == tabTapChi)
                loai = "TC";           // Tạp chí
            else if (tabThongTin.SelectedTab == tabHoiNghi)
                loai = "HN";           // Hội nghị
            else
            {
                MessageBox.Show("Vui lòng chọn tab Tạp chí hoặc Hội nghị");
                return;
            }

            // (nếu vẫn muốn combobox hiển thị đúng loại thì gán luôn)
            cbLoai.SelectedValue = loai;

            try
            {
                using var conn = new SqlConnection(connStr);
                conn.Open();

                // 2. INSERT CÔNG BỐ KHOA HỌC
                string sqlCB = @"
INSERT INTO CongBoKhoaHoc
(TieuDe, LoaiHinh, LinhVuc, TuKhoa, NamCongBo, NgayXuatBan, NgonNgu, GioKhoaHoc)
OUTPUT INSERTED.MaCBKH
VALUES
(@TieuDe, @LoaiHinh, @LinhVuc, @TuKhoa, @Nam, @Ngay, @NgonNgu, @Gio)";

                using var cmdCB = new SqlCommand(sqlCB, conn);
                cmdCB.Parameters.AddWithValue("@TieuDe", txtTieuDe.Text.Trim());
                cmdCB.Parameters.AddWithValue("@LoaiHinh", loai);                 // 👈 DÙNG LOẠI THEO TAB
                cmdCB.Parameters.AddWithValue("@LinhVuc", txtLinhVuc.Text.Trim());
                cmdCB.Parameters.AddWithValue("@TuKhoa", txtTuKhoa.Text.Trim());
                cmdCB.Parameters.AddWithValue("@Nam", (int)numNam.Value);
                cmdCB.Parameters.AddWithValue("@Ngay", dtNgayXB.Value.Date);
                cmdCB.Parameters.AddWithValue("@NgonNgu", cbNgonNgu.Text.Trim());
                cmdCB.Parameters.AddWithValue("@Gio", (decimal)numGio.Value);

                int maCBKH = Convert.ToInt32(cmdCB.ExecuteScalar());

                // 3. INSERT BẢNG CON TÙY THEO LOẠI
                if (loai == "TC")
                {
                    string sqlTC = @"
INSERT INTO TapChi (MaCBKH, TenTapChi, ISSN, DOI, XepHang)
VALUES (@MaCBKH, @TenTapChi, @ISSN, @DOI, @XepHang)";

                    using var cmdTC = new SqlCommand(sqlTC, conn);
                    cmdTC.Parameters.AddWithValue("@MaCBKH", maCBKH);
                    cmdTC.Parameters.AddWithValue("@TenTapChi", txtTenTapChi.Text.Trim());
                    cmdTC.Parameters.AddWithValue("@ISSN", txtISSN.Text.Trim());
                    cmdTC.Parameters.AddWithValue("@DOI", txtDoi_TapChi.Text.Trim());
                    cmdTC.Parameters.AddWithValue("@XepHang", txtXepHang_TapChi.Text.Trim());
                    cmdTC.ExecuteNonQuery();
                }
                else if (loai == "HN")
                {
                    string sqlHN = @"
INSERT INTO HoiNghi (MaCBKH, TenHoiNghi, DiaDiem, NgayToChuc, ISBN, NhaXuatBan, DOI)
VALUES (@MaCBKH, @TenHoiNghi, @DiaDiem, @NgayToChuc, @ISBN, @NXB, @DOI)";

                    using var cmdHN = new SqlCommand(sqlHN, conn);
                    cmdHN.Parameters.AddWithValue("@MaCBKH", maCBKH);
                    cmdHN.Parameters.AddWithValue("@TenHoiNghi", txtTenHoiNghi.Text.Trim());
                    cmdHN.Parameters.AddWithValue("@DiaDiem", txtDiaDiem.Text.Trim());
                    cmdHN.Parameters.AddWithValue("@NgayToChuc", dtpNgayToChuc.Value.Date);
                    cmdHN.Parameters.AddWithValue("@ISBN", txtISBN.Text.Trim());
                    cmdHN.Parameters.AddWithValue("@NXB", txtNhaXB.Text.Trim());
                    cmdHN.Parameters.AddWithValue("@DOI", txtDOI_HoiNghi.Text.Trim());
                    cmdHN.ExecuteNonQuery();
                }

                // 4. LƯU TÁC GIẢ
                SaveTacGiaToDb(maCBKH);

                // 5. LỌC DGV THEO LOẠI VỪA THÊM
                _currentLoaiFilter = loai;
                LoadCongBo(loai);

                // 6. CLEAR FORM
                ClearAllForNew();

                MessageBox.Show("Đã thêm công bố");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm!\n" + ex.Message);
            }
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCongBo.CurrentRow == null) return;
            int maCBKH = Convert.ToInt32(dgvCongBo.CurrentRow.Cells["colMaCBKH"].Value);

            if (MessageBox.Show("Xóa công bố này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            try
            {
                using var conn = new SqlConnection(connStr);
                conn.Open();

                void ExecDel(string sql)
                {
                    using var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ma", maCBKH);
                    cmd.ExecuteNonQuery();
                }

                ExecDel("DELETE FROM CongBo_TacGia WHERE MaCBKH=@Ma");
                ExecDel("DELETE FROM TapChi WHERE MaCBKH=@Ma");
                ExecDel("DELETE FROM HoiNghi WHERE MaCBKH=@Ma");
                ExecDel("DELETE FROM CongBoKhoaHoc WHERE MaCBKH=@Ma");

                LoadCongBo(_currentLoaiFilter);
                ClearAllForNew();
                MessageBox.Show("Đã xóa");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa!\n" + ex.Message);
            }
        }

        void LoadGiangVien()
        {
            using var conn = new SqlConnection(connStr);
            string sql = @"SELECT MaCB, HoTen, DonViCongTac, HocHam, HocVi FROM GiangVien";
            using var da = new SqlDataAdapter(sql, conn);
            var dt = new DataTable();
            da.Fill(dt);

            cbGiangVien.DataSource = dt;
            cbGiangVien.DisplayMember = "HoTen";
            cbGiangVien.ValueMember = "MaCB";
            cbGiangVien.SelectedIndex = -1;
        }
        void InitTacGiaTable()
        {
            if (dtTacGia.Columns.Count == 0)
            {
                dtTacGia.Columns.Add("MaCB", typeof(string));
                dtTacGia.Columns.Add("HoTen");
                dtTacGia.Columns.Add("DonViCongTac");
                dtTacGia.Columns.Add("HocHam");
                dtTacGia.Columns.Add("HocVi");
                dtTacGia.Columns.Add("VaiTro");
                dtTacGia.Columns.Add("TyLeDongGop", typeof(int));
            }

            dgvTacGia.AutoGenerateColumns = false;
            dgvTacGia.DataSource = dtTacGia;

            colHoTen.DataPropertyName = "HoTen";
            colDonViCongTac.DataPropertyName = "DonViCongTac";
            colHocHam.DataPropertyName = "HocHam";
            colHocVi.DataPropertyName = "HocVi";
            colVaiTro.DataPropertyName = "VaiTro";
            colTyLeDongGop.DataPropertyName = "TyLeDongGop";
        }

        private void FrmCongBoKhoaHoc_Load(object sender, EventArgs e)
        {
            LoadLoaiHinh();
            LoadCongBo();
            LoadGiangVien();
            LoadNgonNgu();
            InitTacGiaTable();
            InitVaiTro();
            colNgayToChuc.Visible = false;  // vì tab đầu là Tạp chí


            // mapping dgv công bố
            colMaCBKH.DataPropertyName = "MaCBKH";
            colTieuDe.DataPropertyName = "TieuDe";
            colTenLoaiHinh.DataPropertyName = "TenLoaiHinh";
            colLoaiHinhMa.DataPropertyName = "LoaiHinh";
            colLinhVuc.DataPropertyName = "LinhVuc";
            colNam.DataPropertyName = "NamCongBo";
            colTuKhoa.DataPropertyName = "TuKhoa";
            colNgonNgu.DataPropertyName = "NgonNgu";
            colNgayXB.DataPropertyName = "NgayXuatBan";
            colGioKH.DataPropertyName = "GioKhoaHoc";
            colNgayToChuc.DataPropertyName = "NgayToChuc";
            colXepHang.DataPropertyName = "XepHang_NXB";
            colDOI.DataPropertyName = "DOI";
            colTenNguon.DataPropertyName = "TenNguon";
            colISSN.DataPropertyName = "ISSN_ISBN";

            // mặc định TẠP CHÍ
            tabThongTin.SelectedTab = tabTapChi;
            _currentLoaiFilter = "TC";
            LoadCongBo("TC");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCongBo.CurrentRow == null) return;

            int ma = Convert.ToInt32(dgvCongBo.CurrentRow.Cells["colMaCBKH"].Value);

            using var conn = new SqlConnection(connStr);
            conn.Open();

            // 1. Xác định loại hình theo tab đang chọn
            string loai;
            if (tabThongTin.SelectedTab == tabTapChi)
                loai = "TC";
            else if (tabThongTin.SelectedTab == tabHoiNghi)
                loai = "HN";
            else
                loai = cbLoai.SelectedValue?.ToString() ?? "TC";

            // 2. UPDATE bảng CongBoKhoaHoc
            string sqlCB = @"
UPDATE CongBoKhoaHoc SET
    TieuDe=@TieuDe, 
    LoaiHinh=@LoaiHinh, 
    LinhVuc=@LinhVuc, 
    TuKhoa=@TuKhoa,
    NamCongBo=@Nam, 
    NgayXuatBan=@Ngay, 
    NgonNgu=@NgonNgu, 
    GioKhoaHoc=@Gio
WHERE MaCBKH=@Ma";

            using (var cmd = new SqlCommand(sqlCB, conn))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@TieuDe", txtTieuDe.Text.Trim());
                cmd.Parameters.AddWithValue("@LoaiHinh", loai);                     // chỉ 1 lần
                cmd.Parameters.AddWithValue("@LinhVuc", txtLinhVuc.Text.Trim());
                cmd.Parameters.AddWithValue("@TuKhoa", txtTuKhoa.Text.Trim());
                cmd.Parameters.AddWithValue("@Nam", (int)numNam.Value);
                cmd.Parameters.AddWithValue("@Ngay", dtNgayXB.Value.Date);
                cmd.Parameters.AddWithValue("@NgonNgu", cbNgonNgu.Text.Trim());
                cmd.Parameters.AddWithValue("@Gio", (decimal)numGio.Value);
                cmd.ExecuteNonQuery();
            }

            // 3. UPDATE chi tiết theo loại hình
            if (loai == "TC")
            {
                string sqlTC = @"
UPDATE TapChi SET
    TenTapChi=@Ten, 
    ISSN=@ISSN, 
    XepHang=@XepHang, 
    DOI=@DOI
WHERE MaCBKH=@Ma";

                using var cmdTC = new SqlCommand(sqlTC, conn);
                cmdTC.Parameters.AddWithValue("@Ma", ma);
                cmdTC.Parameters.AddWithValue("@Ten", txtTenTapChi.Text.Trim());
                cmdTC.Parameters.AddWithValue("@ISSN", txtISSN.Text.Trim());
                cmdTC.Parameters.AddWithValue("@XepHang", txtXepHang_TapChi.Text.Trim());
                cmdTC.Parameters.AddWithValue("@DOI", txtDoi_TapChi.Text.Trim());
                cmdTC.ExecuteNonQuery();
            }
            else if (loai == "HN")
            {
                string sqlHN = @"
UPDATE HoiNghi SET
    TenHoiNghi=@Ten, 
    DiaDiem=@DiaDiem, 
    NgayToChuc=@Ngay,
    ISBN=@ISBN, 
    NhaXuatBan=@NXB, 
    DOI=@DOI
WHERE MaCBKH=@Ma";

                using var cmdHN = new SqlCommand(sqlHN, conn);
                cmdHN.Parameters.AddWithValue("@Ma", ma);
                cmdHN.Parameters.AddWithValue("@Ten", txtTenHoiNghi.Text.Trim());
                cmdHN.Parameters.AddWithValue("@DiaDiem", txtDiaDiem.Text.Trim());
                cmdHN.Parameters.AddWithValue("@Ngay", dtpNgayToChuc.Value.Date);
                cmdHN.Parameters.AddWithValue("@ISBN", txtISBN.Text.Trim());
                cmdHN.Parameters.AddWithValue("@NXB", txtNhaXB.Text.Trim());
                cmdHN.Parameters.AddWithValue("@DOI", txtDOI_HoiNghi.Text.Trim());
                cmdHN.ExecuteNonQuery();
            }

            // 4. Lưu tác giả + refresh lưới
            SaveTacGiaToDb(ma);
            LoadCongBo(_currentLoaiFilter);
            MessageBox.Show("Đã cập nhật");
        }

        private void btnThemTacGia_Click(object sender, EventArgs e)
        {

            if (cbGiangVien.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn giảng viên");
                return;
            }
            if (string.IsNullOrWhiteSpace(cbVaiTro.Text))
            {
                MessageBox.Show("Vui lòng chọn vai trò");
                return;
            }

            int tyLe = (int)numTyLe.Value;
            if (tyLe <= 0)
            {
                MessageBox.Show("Tỷ lệ > 0");
                return;
            }

            string maCB = cbGiangVien.SelectedValue.ToString();
            if (dtTacGia.AsEnumerable().Any(r => r["MaCB"].ToString() == maCB))
            {
                MessageBox.Show("Giảng viên đã tồn tại");
                return;
            }

            int tong = dtTacGia.AsEnumerable().Sum(r => r.Field<int>("TyLeDongGop"));
            if (tong + tyLe > 100)
            {
                MessageBox.Show("Tổng tỷ lệ không > 100%");
                return;
            }

            DataRowView gv = (DataRowView)cbGiangVien.SelectedItem;
            dtTacGia.Rows.Add(
                gv["MaCB"].ToString(),
                gv["HoTen"].ToString(),
                gv["DonViCongTac"].ToString(),
                gv["HocHam"].ToString(),
                gv["HocVi"].ToString(),
                cbVaiTro.Text,
                tyLe
            );

            lblTongTyLe.Text = (tong + tyLe).ToString();
            cbGiangVien.SelectedIndex = -1;
            cbVaiTro.SelectedIndex = 1;
            numTyLe.Value = 0;
        }

        void LoadNgonNgu()
        {
            cbNgonNgu.Items.Clear();
            cbNgonNgu.Items.Add("Tiếng Việt");
            cbNgonNgu.Items.Add("Tiếng Anh");
            cbNgonNgu.SelectedIndex = -1;
        }
        private void btnXoaTacGia_Click(object sender, EventArgs e)
        {
            if (dgvTacGia.CurrentRow == null) return;

            dtTacGia.Rows.RemoveAt(dgvTacGia.CurrentRow.Index);
            int tong = dtTacGia.AsEnumerable().Sum(r => r.Field<int>("TyLeDongGop"));
            lblTongTyLe.Text = tong.ToString();
        }
        private void LoadLoaiHinh()
        {
            using var conn = new SqlConnection(connStr);
            using var da = new SqlDataAdapter("SELECT MaLoai, TenLoai FROM LoaiHinhCongBo", conn);
            var dt = new DataTable();
            da.Fill(dt);

            cbLoai.DataSource = dt;
            cbLoai.DisplayMember = "TenLoai";
            cbLoai.ValueMember = "MaLoai";
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearAllForNew();

        }
        void ClearAllForNew()
        {
            _selectedMaCBKH = null;
            dgvCongBo.ClearSelection();

            txtTieuDe.Clear();
            txtLinhVuc.Clear();
            txtTuKhoa.Clear();

            cbLoai.SelectedIndex = -1;
            cbNgonNgu.SelectedIndex = -1;

            numNam.Value = DateTime.Now.Year;
            numGio.Value = 0;
            dtNgayXB.Value = DateTime.Now;

            cbGiangVien.SelectedIndex = -1;
            cbVaiTro.SelectedIndex = 0;
            numTyLe.Value = 0;
            dtTacGia.Clear();
            dgvTacGia.ClearSelection();
            lblTongTyLe.Text = "0";

            txtTenTapChi.Clear();
            txtISSN.Clear();
            txtDoi_TapChi.Clear();
            txtXepHang_TapChi.Clear();

            txtTenHoiNghi.Clear();
            txtDiaDiem.Clear();
            dtpNgayToChuc.Value = DateTime.Now;
            txtISBN.Clear();
            txtNhaXB.Clear();
            txtDOI_HoiNghi.Clear();

            tabThongTinCongBo.SelectedTab = tabThongTinChung;
        }

        private void tabThongTin_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Xác định loại filter theo tab
            if (tabThongTin.SelectedTab == tabTapChi)
                _currentLoaiFilter = "TC";
            else if (tabThongTin.SelectedTab == tabHoiNghi)
                _currentLoaiFilter = "HN";
            else
                _currentLoaiFilter = null;   // tất cả

            // Đồng bộ combobox Loại (nếu cần)
            if (_currentLoaiFilter != null)
                cbLoai.SelectedValue = _currentLoaiFilter;

            // Ẩn/hiện cột Ngày tổ chức
            colNgayToChuc.Visible = (_currentLoaiFilter == "HN");

            // Load lại dữ liệu theo loại
            LoadCongBo(_currentLoaiFilter);
        }
    }
}
