using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLySach
{
    public partial class FormChiTietHoaDon : Form
    {
        string connectionString = "Data Source=DESKTOP-SH3T623;" +
            "Initial Catalog=QuanLyBanSach;" +
            "Integrated Security=True;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True";

        public FormChiTietHoaDon()
        {
            InitializeComponent();
            this.Load += FormChiTietHoaDon_Load;
        }

        private void FormChiTietHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvChiTietHoaDon.CellClick += dgvCTHD_CellClick;
        }

        // Load dữ liệu
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM ChiTietHoaDon";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvChiTietHoaDon.DataSource = dt;
                    dgvChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
                }
            }
        }

        // Hiển thị dòng chọn lên textbox
        private void dgvCTHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChiTietHoaDon.Rows[e.RowIndex];
                txtMaCTHD.Text = row.Cells["MaHD"].Value?.ToString();
                txtMaSachCTHD.Text = row.Cells["MaSach"].Value?.ToString();
                txtSoLuongCTHD.Text = row.Cells["SoLuong"].Value?.ToString();
                txtGiaBanCTHD.Text = row.Cells["GiaBan"].Value?.ToString();
                txtGhiChuCTHD.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO ChiTietHoaDon (MaHD, MaSach, SoLuong, GiaBan, GhiChu) " +
                                   "VALUES (@MaHD, @MaSach, @SoLuong, @GiaBan, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaHD", txtMaCTHD.Text);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSachCTHD.Text);
                    cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuongCTHD.Text));
                    cmd.Parameters.AddWithValue("@GiaBan", decimal.Parse(txtGiaBanCTHD.Text));
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChuCTHD.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0) MessageBox.Show("Thêm thành công!");
                    else MessageBox.Show("Không thêm được!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCTHD.Text) || string.IsNullOrEmpty(txtMaSachCTHD.Text))
            {
                MessageBox.Show("Chọn chi tiết để sửa!");
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE ChiTietHoaDon " +
                                   "SET SoLuong=@SoLuong, GiaBan=@GiaBan, GhiChu=@GhiChu " +
                                   "WHERE MaHD=@MaHD AND MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaHD", txtMaCTHD.Text);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSachCTHD.Text);
                    cmd.Parameters.AddWithValue("@SoLuong", int.Parse(txtSoLuongCTHD.Text));
                    cmd.Parameters.AddWithValue("@GiaBan", decimal.Parse(txtGiaBanCTHD.Text));
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChuCTHD.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0) MessageBox.Show("Sửa thành công!");
                    else MessageBox.Show("Không tìm thấy để sửa!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCTHD.Text) || string.IsNullOrEmpty(txtMaSachCTHD.Text))
            {
                MessageBox.Show("Chọn chi tiết để xóa!");
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM ChiTietHoaDon WHERE MaHD=@MaHD AND MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaHD", txtMaCTHD.Text);
                    cmd.Parameters.AddWithValue("@MaSach", txtMaSachCTHD.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0) MessageBox.Show("Xóa thành công!");
                    else MessageBox.Show("Không tìm thấy để xóa!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThoatCTHD_Click(object sender, EventArgs e)
        {

            // Hiển thị hộp thoại xác nhận
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Nếu người dùng chọn Yes → đóng form
            if (result == DialogResult.Yes)
            {
                this.Close();
            }

        }
    }
}
