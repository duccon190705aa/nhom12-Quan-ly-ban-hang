using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace QuanLySach
{
    public partial class FormNhanVien : Form
    {
        string connectionString = @"Data Source=DESKTOP-SH3T623;Initial Catalog=QuanLyBanSach;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        public FormNhanVien()
        {
            InitializeComponent();
            LoadData();

            // Thiết lập ComboBox Giới Tính
            cbGioiTinhNV.Items.Add("Nam");
            cbGioiTinhNV.Items.Add("Nữ");
            cbGioiTinhNV.DropDownStyle = ComboBoxStyle.DropDownList;

            // Gắn sự kiện nút và DataGridView
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
        }

        // Load dữ liệu
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM NhanVien", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvNhanVien.AutoGenerateColumns = true;
                    dgvNhanVien.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // Thêm nhân viên
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNhanVien.Text, out int maNV))
            {
                MessageBox.Show("Mã nhân viên phải là số!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO NhanVien 
                                    (MaNV, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, Email, NgayVaoLam)
                                     VALUES (@Ma, @HoTen, @NgaySinh, @GioiTinh, @SDT, @DiaChi, @Email, @NgayVaoLam)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maNV;
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtHoTenNV.Text.Trim();
                    cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtNgaySinhNV.Value.Date;
                    cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value = cbGioiTinhNV.Text;
                    cmd.Parameters.Add("@SDT", SqlDbType.NVarChar, 15).Value = txtSDTNV.Text.Trim();
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = txtDiaChiNV.Text.Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtEmailNV.Text.Trim();
                    cmd.Parameters.Add("@NgayVaoLam", SqlDbType.Date).Value = dtNgayVaoLam.Value.Date;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm nhân viên thành công!");
                LoadData();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Mã nhân viên đã tồn tại, hãy nhập mã khác!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        // Sửa nhân viên
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNhanVien.Text, out int maNV))
            {
                MessageBox.Show("Chọn nhân viên để sửa!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE NhanVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh,
                                     SDT=@SDT, DiaChi=@DiaChi, Email=@Email, NgayVaoLam=@NgayVaoLam
                                     WHERE MaNV=@Ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = maNV;
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtHoTenNV.Text.Trim();
                    cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtNgaySinhNV.Value.Date;
                    cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value = cbGioiTinhNV.Text;
                    cmd.Parameters.Add("@SDT", SqlDbType.NVarChar, 15).Value = txtSDTNV.Text.Trim();
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = txtDiaChiNV.Text.Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtEmailNV.Text.Trim();
                    cmd.Parameters.Add("@NgayVaoLam", SqlDbType.Date).Value = dtNgayVaoLam.Value.Date;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) MessageBox.Show("Không tìm thấy nhân viên để sửa!");
                    else MessageBox.Show("Sửa nhân viên thành công!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        // Xóa nhân viên
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNhanVien.Text.Trim(), out int maNV))
            {
                MessageBox.Show("Nhập Mã NV hợp lệ!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM NhanVien WHERE MaNV=@Ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Ma", maNV);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0) MessageBox.Show("Xóa nhân viên thành công!");
                    else MessageBox.Show("Không tìm thấy nhân viên!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Click DataGridView để đổ dữ liệu ra TextBox
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNhanVien.Text = row.Cells["MaNV"].Value.ToString();
                txtHoTenNV.Text = row.Cells["HoTen"].Value.ToString();
                dtNgaySinhNV.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                cbGioiTinhNV.Text = row.Cells["GioiTinh"].Value.ToString();
                txtSDTNV.Text = row.Cells["SDT"].Value.ToString();
                txtDiaChiNV.Text = row.Cells["DiaChi"].Value.ToString();
                txtEmailNV.Text = row.Cells["Email"].Value.ToString();
                dtNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
            }
        }

        

        }

       

        }
    
