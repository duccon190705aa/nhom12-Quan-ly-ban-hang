using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySach
{
    public partial class FormSach : Form
    {
        // Chuỗi kết nối SQL Server
        string connectionString = "Data Source=DESKTOP-SH3T623;" +
            "Initial Catalog=QuanLyBanSach;" +
            "Integrated Security=True;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True";

        public FormSach()
        {
            InitializeComponent();
            LoadData();
            LoadLoaiSach();
        }

        // Load dữ liệu bảng Sách lên DataGridView
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string query = "SELECT * FROM Sach";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // test số dòng
                    MessageBox.Show("Số dòng lấy được: " + dt.Rows.Count);

                    dgvSach.AutoGenerateColumns = true;
                    dgvSach.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // Load dữ liệu bảng LoaiSach lên ComboBox
        private void LoadLoaiSach()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MaLoaiSach, TenLoaiSach FROM LoaiSach";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbLoaiSach.DisplayMember = "TenLoaiSach";
                cbLoaiSach.ValueMember = "MaLoaiSach";
                cbLoaiSach.DataSource = dt;
            }
        }

        // Thêm sách mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            int newMaSach = 1;

            // Lấy MaSach mới = MAX(MaSach) + 1
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmdGetId = new SqlCommand("SELECT ISNULL(MAX(MaSach),0) + 1 FROM Sach", conn);
                newMaSach = (int)cmdGetId.ExecuteScalar();
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO Sach (MaSach, TenSach, TacGia, SoLuong, GiaBan, MaLoaiSach, GhiChu) 
                             VALUES (@MaSach, @TenSach, @TacGia, @SoLuong, @GiaBan, @MaLoaiSach, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Gán tham số
                    cmd.Parameters.AddWithValue("@MaSach", newMaSach);
                    cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text.Trim());
                    cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text.Trim());

                    if (!int.TryParse(txtSoLuong.Text, out int soLuong))
                    {
                        MessageBox.Show("Số lượng phải là số!");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);

                    if (!decimal.TryParse(txtGiaBan.Text, out decimal giaBan))
                    {
                        MessageBox.Show("Giá bán phải là số!");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@GiaBan", giaBan);

                    cmd.Parameters.AddWithValue("@MaLoaiSach", cbLoaiSach.SelectedValue);
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());

                    // Thực thi
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm sách thành công!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm sách: " + ex.Message);
                }
            }
        }

        // Sửa sách
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaSach.Text, out int maSach))
            {
                MessageBox.Show("Vui lòng chọn sách để sửa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Sach 
                                 SET TenSach=@TenSach, TacGia=@TacGia, SoLuong=@SoLuong, 
                                     GiaBan=@GiaBan, MaLoaiSach=@MaLoaiSach, GhiChu=@GhiChu 
                                 WHERE MaSach=@MaSach";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@MaSach", maSach);
                cmd.Parameters.AddWithValue("@TenSach", txtTenSach.Text);
                cmd.Parameters.AddWithValue("@TacGia", txtTacGia.Text);

                if (!int.TryParse(txtSoLuong.Text, out int soLuong))
                {
                    MessageBox.Show("Số lượng phải là số!");
                    return;
                }
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);

                if (!decimal.TryParse(txtGiaBan.Text, out decimal giaBan))
                {
                    MessageBox.Show("Giá bán phải là số!");
                    return;
                }
                cmd.Parameters.AddWithValue("@GiaBan", giaBan);

                cmd.Parameters.AddWithValue("@MaLoaiSach", cbLoaiSach.SelectedValue);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        // Xóa sách
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaSach.Text, out int maSach))
            {
                MessageBox.Show("Vui lòng chọn sách để xóa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Bắt đầu transaction để tránh lỗi dở chừng
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Xóa trong ChiTietHoaDon
                    string queryCTHD = "DELETE FROM ChiTietHoaDon WHERE MaSach=@MaSach";
                    using (SqlCommand cmd1 = new SqlCommand(queryCTHD, conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@MaSach", maSach);
                        cmd1.ExecuteNonQuery();
                    }

                    // Xóa trong ChiTietPhieuNhap
                    string queryCTPN = "DELETE FROM ChiTietPhieuNhap WHERE MaSach=@MaSach";
                    using (SqlCommand cmd2 = new SqlCommand(queryCTPN, conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@MaSach", maSach);
                        cmd2.ExecuteNonQuery();
                    }

                    // Cuối cùng xóa trong bảng Sach
                    string querySach = "DELETE FROM Sach WHERE MaSach=@MaSach";
                    using (SqlCommand cmd3 = new SqlCommand(querySach, conn, transaction))
                    {
                        cmd3.Parameters.AddWithValue("@MaSach", maSach);
                        cmd3.ExecuteNonQuery();
                    }

                    // Commit nếu không có lỗi
                    transaction.Commit();
                    MessageBox.Show("Xóa sách thành công!");
                }
                catch (Exception ex)
                {
                    // Rollback nếu có lỗi
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi xóa sách: " + ex.Message);
                }
            }

            LoadData();
        }

        // Khi click vào DataGridView để load dữ liệu lên các TextBox
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];

                txtMaSach.Text = row.Cells["MaSach"].Value?.ToString() ?? "";
                txtTenSach.Text = row.Cells["TenSach"].Value?.ToString() ?? "";
                txtTacGia.Text = row.Cells["TacGia"].Value?.ToString() ?? "";
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString() ?? "0";  // int → mặc định 0
                txtGiaBan.Text = row.Cells["GiaBan"].Value?.ToString() ?? "0";   // int → mặc định 0

                if (row.Cells["MaLoaiSach"].Value != null)
                    cbLoaiSach.SelectedValue = row.Cells["MaLoaiSach"].Value;

                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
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
