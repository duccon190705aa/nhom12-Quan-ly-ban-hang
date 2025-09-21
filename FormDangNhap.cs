using System;
using System.Windows.Forms;

namespace QuanLySach
{
    public partial class FormDangNhap : Form
    {
        // Tài kho?n m?c ??nh (test)
        private readonly string taiKhoanMacDinh = "hadanghop";
        private readonly string matKhauMacDinh = "123456";

        public FormDangNhap()
        {
            InitializeComponent();

            // M?c ??nh ?n m?t kh?u
            txtMatKhau.UseSystemPasswordChar = true;

            // (N?u ch?a ???c g?n trong Designer) ??m b?o event ?ã ???c ??ng ký
            btnDangNhap.Click += btnDangNhap_Click;
            btnThoat.Click += btnThoat_Click;
            cbHienMatKhau.CheckedChanged += cbHienMatKhau_CheckedChanged;
            this.FormClosing += FormDangNhap_FormClosing;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string dangnhap = txtTenDangNhap.Text.Trim();
            string matkhau = txtMatKhau.Text.Trim();

            // Ki?m tra r?ng
            if (string.IsNullOrEmpty(dangnhap) || string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nh?p tên ??ng nh?p và m?t kh?u.", "Thi?u thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // N?u nh?p ?úng -> m? FormMain
            if (dangnhap == taiKhoanMacDinh && matkhau == matKhauMacDinh)
            {
                var f = new FormMain();
                f.StartPosition = FormStartPosition.CenterScreen;

                // Khi FormMain ?óng, g?i Application.Exit() ?? k?t thúc ?ng d?ng (không hi?n h?p xác nh?n c?a FormDangNhap)
                f.FormClosed += (s, args) => Application.Exit();

                f.Show();    // m? main (không modal)
                this.Hide(); // ?n form ??ng nh?p
            }
            else
            {
                // Sai thì báo l?i, xóa m?t kh?u và focus l?i
                MessageBox.Show("Tên ??ng nh?p ho?c m?t kh?u không ?úng.", "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var rs = MessageBox.Show("B?n có th?t s? mu?n thoát không?", "Xác nh?n", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Hi?n/?n m?t kh?u
        private void cbHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            // n?u Checked = true -> hi?n m?t kh?u (UseSystemPasswordChar = false)
            txtMatKhau.UseSystemPasswordChar = !cbHienMatKhau.Checked;
        }

        // Khi ng??i dùng ?óng form b?ng nút X (user-initiated) -> hi?n xác nh?n.
        // N?u close do code (ví d? Application.Exit() ho?c f.FormClosed => Application.Exit()), CloseReason s? khác nên không h?i.
        private void FormDangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var rs = MessageBox.Show("B?n có ch?c mu?n thoát?", "Xác nh?n", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rs != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
