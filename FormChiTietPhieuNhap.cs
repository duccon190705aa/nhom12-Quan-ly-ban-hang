using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLySach
{
    public partial class FormChiTietPhieuNhap : Form
    {
        string connectionString = "Data Source=DESKTOP-SH3T623;" +
            "Initial Catalog=QuanLyBanSach;" +
            "Integrated Security=True;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True";

        public FormChiTietPhieuNhap()
        {
            InitializeComponent();
            this.Load += FormChiTietPhieuNhap_Load;
        }

        private void FormChiTietPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvCTPhieuNhap.CellClick += dgvCTPN_CellClick;
        }

        // Load dữ liệu
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM ChiTietPhieuNhap";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCTPhieuNhap.DataSource = dt;
                    dgvCTPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
                }
            }
        }

        // Click chọn dòng
        private void dgvCTPN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCTPhieuNhap.Rows[e.RowIndex].Cells["MaPhieuNhap"].Value != null)
            {
                DataGridViewRow row = dgvCTPhieuNhap.Rows[e.RowIndex];
                txtMaCTPN.Text = row.Cells["MaPhieuNhap"].Value.ToString();
                txtMaSachCTPN.Text = row.Cells["MaSach"].Value.ToString();
                txtSoLuongCTPN.Text = row.Cells["SoLuong"].Value.ToString();
                txtGiaNhapCTPN.Text = row.Cells["GiaNhap"].Value.ToString();
                txtGhiChuCTPN.Text = row.Cells["GhiChu"].Value.ToString();
            }
        }

        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaSach, SoLuong, GiaNhap, GhiChu) " +
                                   "VALUES (@MaPN, @MaSach, @SoLuong, @GiaNhap, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.Add("@MaPN", SqlDbType.Int).Value = int.Parse(txtMaCTPN.Text);
                    cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = int.Parse(txtMaSachCTPN.Text);
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = int.Parse(txtSoLuongCTPN.Text);
                    cmd.Parameters.Add("@GiaNhap", SqlDbType.Decimal).Value = decimal.Parse(txtGiaNhapCTPN.Text);
                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 100).Value = txtGhiChuCTPN.Text;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Thêm thành công!");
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
            if (string.IsNullOrEmpty(txtMaCTPN.Text) || string.IsNullOrEmpty(txtMaSachCTPN.Text))
            {
                MessageBox.Show("Chọn chi tiết phiếu nhập cần sửa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE ChiTietPhieuNhap " +
                                   "SET SoLuong=@SoLuong, GiaNhap=@GiaNhap, GhiChu=@GhiChu " +
                                   "WHERE MaPhieuNhap=@MaPN AND MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.Add("@MaPN", SqlDbType.Int).Value = int.Parse(txtMaCTPN.Text);
                    cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = int.Parse(txtMaSachCTPN.Text);
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = int.Parse(txtSoLuongCTPN.Text);
                    cmd.Parameters.Add("@GiaNhap", SqlDbType.Decimal).Value = decimal.Parse(txtGiaNhapCTPN.Text);
                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 100).Value = txtGhiChuCTPN.Text;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Sửa thành công!");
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
            if (string.IsNullOrEmpty(txtMaCTPN.Text) || string.IsNullOrEmpty(txtMaSachCTPN.Text))
            {
                MessageBox.Show("Chọn chi tiết phiếu nhập cần xóa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM ChiTietPhieuNhap WHERE MaPhieuNhap=@MaPN AND MaSach=@MaSach";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.Add("@MaPN", SqlDbType.Int).Value = int.Parse(txtMaCTPN.Text);
                    cmd.Parameters.Add("@MaSach", SqlDbType.Int).Value = int.Parse(txtMaSachCTPN.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Xóa thành công!");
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

        private void btnThoatCTPN_Click(object sender, EventArgs e)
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
