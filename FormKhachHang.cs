using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLySach
{
    public partial class FormKhachHang : Form
    {
        string connectionString = @"Data Source=DESKTOP-SH3T623;Initial Catalog=QuanLyBanSach;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        public FormKhachHang()
        {
            InitializeComponent();
            LoadData();

            // Thiết lập ComboBox Giới Tính
            cbGioiTinh.Items.Add("Nam");
            cbGioiTinh.Items.Add("Nữ");
            cbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;

            // Gắn sự kiện
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
        }

        // Load dữ liệu lên DataGridView
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM KhachHang", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKhachHang.AutoGenerateColumns = true;
                    dgvKhachHang.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // Thêm khách hàng
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKhachHang.Text, out int maKH))
            {
                MessageBox.Show("Mã khách hàng phải là số!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO KhachHang (MaKH, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, Email, GhiChu)
                                     VALUES (@Ma, @HoTen, @NgaySinh, @GioiTinh, @SDT, @DiaChi, @Email, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maKH;
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtHoTen.Text.Trim();
                    cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtNgaySinh.Value.Date;
                    cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value = cbGioiTinh.Text;
                    cmd.Parameters.Add("@SDT", SqlDbType.NVarChar, 15).Value = txtSDT.Text.Trim();
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = txtDiaChi.Text.Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value = txtGhiChu.Text.Trim();

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm khách hàng thành công!");
                LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Mã khách hàng đã tồn tại, hãy nhập mã khác!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        // Sửa khách hàng
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKhachHang.Text, out int maKH))
            {
                MessageBox.Show("Chọn khách hàng để sửa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE KhachHang SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh,
                                     SDT=@SDT, DiaChi=@DiaChi, Email=@Email, GhiChu=@GhiChu WHERE MaKH=@Ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maKH;
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtHoTen.Text.Trim();
                    cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtNgaySinh.Value.Date;
                    cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value = cbGioiTinh.Text;
                    cmd.Parameters.Add("@SDT", SqlDbType.NVarChar, 15).Value = txtSDT.Text.Trim();
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = txtDiaChi.Text.Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value = txtGhiChu.Text.Trim();

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) MessageBox.Show("Không tìm thấy khách hàng để sửa!");
                    else MessageBox.Show("Sửa khách hàng thành công!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        // Xóa khách hàng
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKhachHang.Text, out int maKH))
            {
                MessageBox.Show("Chọn khách hàng để xóa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM KhachHang WHERE MaKH=@Ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maKH;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) MessageBox.Show("Không tìm thấy khách hàng để xóa!");
                    else MessageBox.Show("Xóa khách hàng thành công!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        // Click DataGridView để đổ dữ liệu ra TextBox
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKhachHang.Text = row.Cells["MaKH"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                dtNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                cbGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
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
