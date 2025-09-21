namespace QuanLySach
{
    partial class FormSach
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            dgvSach = new DataGridView();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            txtMaSach = new TextBox();
            txtTenSach = new TextBox();
            txtGiaBan = new TextBox();
            txtTacGia = new TextBox();
            txtGhiChu = new TextBox();
            txtSoLuong = new TextBox();
            cbLoaiSach = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(236, 9);
            label1.Name = "label1";
            label1.Size = new Size(149, 27);
            label1.TabIndex = 0;
            label1.Text = "Quản Lý Sách";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 67);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã Sách";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 105);
            label3.Name = "label3";
            label3.Size = new Size(54, 15);
            label3.TabIndex = 2;
            label3.Text = "Tên Sách";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 146);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 3;
            label4.Text = "Tác Giả ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 185);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 4;
            label5.Text = "Số Lượng";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(311, 67);
            label6.Name = "label6";
            label6.Size = new Size(47, 15);
            label6.TabIndex = 5;
            label6.Text = "Giá Bán";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(311, 105);
            label7.Name = "label7";
            label7.Size = new Size(77, 15);
            label7.TabIndex = 6;
            label7.Text = "Mã Loại Sách";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(311, 146);
            label8.Name = "label8";
            label8.Size = new Size(50, 15);
            label8.TabIndex = 7;
            label8.Text = "Ghi Chú";
            // 
            // dgvSach
            // 
            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.Location = new Point(12, 217);
            dgvSach.Name = "dgvSach";
            dgvSach.Size = new Size(666, 150);
            dgvSach.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(34, 387);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(188, 387);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(353, 387);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(522, 387);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 12;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtMaSach
            // 
            txtMaSach.Location = new Point(111, 59);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.Size = new Size(100, 23);
            txtMaSach.TabIndex = 13;
            // 
            // txtTenSach
            // 
            txtTenSach.Location = new Point(111, 97);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(100, 23);
            txtTenSach.TabIndex = 14;
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(415, 59);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(100, 23);
            txtGiaBan.TabIndex = 15;
            // 
            // txtTacGia
            // 
            txtTacGia.Location = new Point(111, 138);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.Size = new Size(100, 23);
            txtTacGia.TabIndex = 17;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(415, 138);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(100, 23);
            txtGhiChu.TabIndex = 18;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(111, 177);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(100, 23);
            txtSoLuong.TabIndex = 19;
            // 
            // cbLoaiSach
            // 
            cbLoaiSach.FormattingEnabled = true;
            cbLoaiSach.Location = new Point(415, 102);
            cbLoaiSach.Name = "cbLoaiSach";
            cbLoaiSach.Size = new Size(121, 23);
            cbLoaiSach.TabIndex = 20;
            // 
            // FormSach
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(690, 428);
            Controls.Add(cbLoaiSach);
            Controls.Add(txtSoLuong);
            Controls.Add(txtGhiChu);
            Controls.Add(txtTacGia);
            Controls.Add(txtGiaBan);
            Controls.Add(txtTenSach);
            Controls.Add(txtMaSach);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvSach);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormSach";
            Text = "FormSach";
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private DataGridView dgvSach;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private TextBox txtMaSach;
        private TextBox txtTenSach;
        private TextBox txtGiaBan;
        private TextBox txtTacGia;
        private TextBox txtGhiChu;
        private TextBox txtSoLuong;
        private ComboBox cbLoaiSach;
    }
}