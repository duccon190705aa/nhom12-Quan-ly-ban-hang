using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLySach
{
    public partial class FormPhieuNhap : Form
    {
        string connectionString = "Data Source=DESKTOP-SH3T623;" +
            "Initial Catalog=QuanLyBanSach;" +
            "Integrated Security=True;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True";

        public FormPhieuNhap()
        {
            InitializeComponent();
            this.Load += FormPhieuNhap_Load;
        }

        private void FormPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvPhieuNhap.CellClick += dgvPhieuNhap_CellClick;
        }

        // Load dữ liệu
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM PhieuNhap";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvPhieuNhap.DataSource = dt;
                    dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
                }
            }
        }

        // Hiển thị dòng chọn lên textbox
        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuNhap.Rows[e.RowIndex];
                txtMaPN.Text = row.Cells["MaPN"].Value?.ToString();
                txtMaNVPN.Text = row.Cells["MaNV"].Value?.ToString();
                txtTongTienNhap.Text = row.Cells["TongTienNhap"].Value?.ToString();
                txtGhiChuPN.Text = row.Cells["GhiChu"].Value?.ToString();
            }
        }

        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO PhieuNhap (MaPN, MaNV, TongTienNhap, GhiChu) " +
                                   "VALUES (@MaPN, @MaNV, @TongTienNhap, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaPN", txtMaPN.Text);
                    cmd.Parameters.AddWithValue("@MaNV", txtMaNVPN.Text);
                    cmd.Parameters.AddWithValue("@TongTienNhap", decimal.Parse(txtTongTienNhap.Text));
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChuPN.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0) MessageBox.Show("Thêm phiếu nhập thành công!");
                    else MessageBox.Show("Không thêm được phiếu nhập!");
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
            if (string.IsNullOrEmpty(txtMaPN.Text))
            {
                MessageBox.Show("Chọn phiếu nhập để sửa!");
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE PhieuNhap " +
                                   "SET MaNV=@MaNV, TongTienNhap=@TongTienNhap, GhiChu=@GhiChu " +
                                   "WHERE MaPN=@MaPN";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaPN", txtMaPN.Text);
                    cmd.Parameters.AddWithValue("@MaNV", txtMaNVPN.Text);
                    cmd.Parameters.AddWithValue("@TongTienNhap", decimal.Parse(txtTongTienNhap.Text));
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChuPN.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0) MessageBox.Show("Sửa phiếu nhập thành công!");
                    else MessageBox.Show("Không tìm thấy phiếu nhập để sửa!");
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
            if (string.IsNullOrEmpty(txtMaPN.Text))
            {
                MessageBox.Show("Chọn phiếu nhập để xóa!");
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM PhieuNhap WHERE MaPN=@MaPN";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaPN", txtMaPN.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0) MessageBox.Show("Xóa phiếu nhập thành công!");
                    else MessageBox.Show("Không tìm thấy phiếu nhập để xóa!");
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

        private void btnThoatPN_Click(object sender, EventArgs e)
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
