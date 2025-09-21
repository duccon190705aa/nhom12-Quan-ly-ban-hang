using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLySach
{
    public partial class FormLoaiSach : Form
    {
        string connectionString = "Data Source=DESKTOP-SH3T623;" +
            "Initial Catalog=QuanLyBanSach;" +
            "Integrated Security=True;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True";

        public FormLoaiSach()
        {
            InitializeComponent();
            LoadData();
        }

        // Load dữ liệu bảng LoaiSach
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM LoaiSach";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvLoaiSach.AutoGenerateColumns = true;
                    dgvLoaiSach.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // Thêm loại sách
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaLoaiSach.Text, out int maLoai))
            {
                MessageBox.Show("Mã loại sách phải là số!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO LoaiSach (MaLoaiSach, TenLoaiSach, GhiChu) 
                                 VALUES (@Ma, @Ten, @GhiChu)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Ma", maLoai);
                cmd.Parameters.AddWithValue("@Ten", txtTenLoaiSach.Text.Trim());
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Thêm thành công!");
            LoadData();
        }

        // Sửa loại sách
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaLoaiSach.Text, out int maLoaiSach))
            {
                MessageBox.Show("Vui lòng chọn loại sách để sửa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE LoaiSach 
                                     SET TenLoaiSach=@TenLoaiSach, GhiChu=@GhiChu
                                     WHERE MaLoaiSach=@MaLoaiSach";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaLoaiSach", maLoaiSach);
                    cmd.Parameters.AddWithValue("@TenLoaiSach", txtTenLoaiSach.Text.Trim());
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        // Xóa loại sách
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaLoaiSach.Text, out int maLoaiSach))
            {
                MessageBox.Show("Vui lòng chọn loại sách để xóa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra có sách nào đang dùng loại này không
                    string checkQuery = "SELECT COUNT(*) FROM Sach WHERE MaLoaiSach=@MaLoaiSach";
                    SqlCommand cmdCheck = new SqlCommand(checkQuery, conn);
                    cmdCheck.Parameters.AddWithValue("@MaLoaiSach", maLoaiSach);
                    int count = (int)cmdCheck.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Không thể xóa! Còn sách thuộc loại này.");
                        return;
                    }

                    // Xóa loại sách
                    string query = "DELETE FROM LoaiSach WHERE MaLoaiSach=@MaLoaiSach";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLoaiSach", maLoaiSach);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Xóa thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        // Khi click vào DataGridView thì đẩy dữ liệu lên textbox
        private void dgvLoaiSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiSach.Rows[e.RowIndex];
                txtMaLoaiSach.Text = row.Cells["MaLoaiSach"].Value.ToString();
                txtTenLoaiSach.Text = row.Cells["TenLoaiSach"].Value.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
            }
        }

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát không?",
                                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
