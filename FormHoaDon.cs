using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLySach
{
    public partial class FormHoaDon : Form
    {
        string connectionString = @"Data Source=DESKTOP-SH3T623;Initial Catalog=QuanLyBanSach;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        public FormHoaDon()
        {
            InitializeComponent();
            this.Load += FormHoaDon_Load;
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvHoaDon.CellClick += dgvHoaDon_CellClick;
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaHD, MaNV, MaKH, NgayLapHD, TongTien, GhiChu FROM HoaDon";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHoaDon.DataSource = dt;
                dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHD"].Value?.ToString();
                txtMaNVHD.Text = row.Cells["MaNV"].Value?.ToString();
                txtMaKHHD.Text = row.Cells["MaKH"].Value?.ToString();
                dtNgayLapHD.Value = Convert.ToDateTime(row.Cells["NgayLapHD"].Value);
                txtTongTienHD.Text = row.Cells["TongTien"].Value?.ToString();
                txtGhiChuHD.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Mã hóa đơn không được để trống!");
                return;
            }

            if (!decimal.TryParse(txtTongTienHD.Text, out decimal tongTien))
            {
                MessageBox.Show("Tổng tiền phải là số hợp lệ!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO HoaDon (MaHD, MaNV, MaKH, NgayLapHD, TongTien, GhiChu) VALUES (@MaHD,@MaNV,@MaKH,@NgayLapHD,@TongTien,@GhiChu)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                    cmd.Parameters.AddWithValue("@MaNV", txtMaNVHD.Text);
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKHHD.Text);
                    cmd.Parameters.AddWithValue("@NgayLapHD", dtNgayLapHD.Value);
                    cmd.Parameters.AddWithValue("@TongTien", tongTien);
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChuHD.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm thành công!");
                }
                LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Mã hóa đơn đã tồn tại!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Chọn hóa đơn cần sửa!");
                return;
            }

            if (!decimal.TryParse(txtTongTienHD.Text, out decimal tongTien))
            {
                MessageBox.Show("Tổng tiền phải là số hợp lệ!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE HoaDon SET MaNV=@MaNV,MaKH=@MaKH,NgayLapHD=@NgayLapHD,TongTien=@TongTien,GhiChu=@GhiChu WHERE MaHD=@MaHD";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                    cmd.Parameters.AddWithValue("@MaNV", txtMaNVHD.Text);
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKHHD.Text);
                    cmd.Parameters.AddWithValue("@NgayLapHD", dtNgayLapHD.Value);
                    cmd.Parameters.AddWithValue("@TongTien", tongTien);
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChuHD.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0) MessageBox.Show("Sửa thành công!");
                    else MessageBox.Show("Không tìm thấy bản ghi để sửa!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Chọn hóa đơn cần xóa!");
                return;
            }

            DialogResult rs = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);
            if (rs != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM HoaDon WHERE MaHD=@MaHD";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0) MessageBox.Show("Xóa thành công!");
                    else MessageBox.Show("Không tìm thấy bản ghi để xóa!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }
    }
}
