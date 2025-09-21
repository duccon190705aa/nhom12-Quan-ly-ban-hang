using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySach
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void menuSach_Click(object sender, EventArgs e)
        {

            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormSach)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormSach f = new FormSach();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();

        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void menuLoaiSach_Click(object sender, EventArgs e)
        {

            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormLoaiSach)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormLoaiSach f = new FormLoaiSach();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }

        private void menuKhachHang_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormKhachHang)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormKhachHang f = new FormKhachHang();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }

        private void menuNhanVien_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormNhanVien)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormNhanVien f = new FormNhanVien();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }

        private void menuHoaDon_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormHoaDon)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormHoaDon f = new FormHoaDon();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }

        private void menuChiTietHoaDon_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormChiTietHoaDon)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormChiTietHoaDon f = new FormChiTietHoaDon();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }

        private void menuPhieuNhap_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormPhieuNhap)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormPhieuNhap f = new FormPhieuNhap();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }

        private void menuChiTietPhieuNhap_Click(object sender, EventArgs e)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is FormChiTietPhieuNhap)
                {
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì tạo mới
            FormChiTietPhieuNhap f = new FormChiTietPhieuNhap();
            f.MdiParent = this;              // đặt cha là FormMain
            f.FormBorderStyle = FormBorderStyle.None; // bỏ viền
            f.Dock = DockStyle.Fill;         // chiếm hết vùng trong FormMain
            f.Show();
        }
    }
}
