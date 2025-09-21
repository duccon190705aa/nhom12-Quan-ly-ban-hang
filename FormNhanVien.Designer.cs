namespace QuanLySach
{
    partial class FormNhanVien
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
            cbGioiTinhNV = new ComboBox();
            txtEmailNV = new TextBox();
            txtDiaChiNV = new TextBox();
            txtSDTNV = new TextBox();
            txtHoTenNV = new TextBox();
            txtMaNhanVien = new TextBox();
            dtNgaySinhNV = new DateTimePicker();
            btnThoat = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dgvNhanVien = new DataGridView();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtNgayVaoLam = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // cbGioiTinhNV
            // 
            cbGioiTinhNV.FormattingEnabled = true;
            cbGioiTinhNV.Location = new Point(151, 142);
            cbGioiTinhNV.Name = "cbGioiTinhNV";
            cbGioiTinhNV.Size = new Size(121, 23);
            cbGioiTinhNV.TabIndex = 47;
            // 
            // txtEmailNV
            // 
            txtEmailNV.Location = new Point(466, 116);
            txtEmailNV.Name = "txtEmailNV";
            txtEmailNV.Size = new Size(133, 23);
            txtEmailNV.TabIndex = 45;
            // 
            // txtDiaChiNV
            // 
            txtDiaChiNV.Location = new Point(464, 87);
            txtDiaChiNV.Name = "txtDiaChiNV";
            txtDiaChiNV.Size = new Size(133, 23);
            txtDiaChiNV.TabIndex = 44;
            // 
            // txtSDTNV
            // 
            txtSDTNV.Location = new Point(466, 55);
            txtSDTNV.Name = "txtSDTNV";
            txtSDTNV.Size = new Size(133, 23);
            txtSDTNV.TabIndex = 43;
            // 
            // txtHoTenNV
            // 
            txtHoTenNV.Location = new Point(151, 113);
            txtHoTenNV.Name = "txtHoTenNV";
            txtHoTenNV.Size = new Size(133, 23);
            txtHoTenNV.TabIndex = 42;
            // 
            // txtMaNhanVien
            // 
            txtMaNhanVien.Location = new Point(151, 55);
            txtMaNhanVien.Name = "txtMaNhanVien";
            txtMaNhanVien.Size = new Size(133, 23);
            txtMaNhanVien.TabIndex = 41;
            // 
            // dtNgaySinhNV
            // 
            dtNgaySinhNV.CustomFormat = "dd/MM/yyyy";
            dtNgaySinhNV.Format = DateTimePickerFormat.Short;
            dtNgaySinhNV.Location = new Point(151, 84);
            dtNgaySinhNV.Name = "dtNgaySinhNV";
            dtNgaySinhNV.Size = new Size(153, 23);
            dtNgaySinhNV.TabIndex = 40;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(522, 391);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 39;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(353, 391);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 38;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(188, 391);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 37;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(34, 391);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 36;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(12, 190);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.Size = new Size(666, 181);
            dgvNhanVien.TabIndex = 35;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(381, 145);
            label9.Name = "label9";
            label9.Size = new Size(83, 15);
            label9.TabIndex = 34;
            label9.Text = "Ngày Vào Làm";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(381, 119);
            label8.Name = "label8";
            label8.Size = new Size(36, 15);
            label8.TabIndex = 33;
            label8.Text = "Email";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(381, 90);
            label7.Name = "label7";
            label7.Size = new Size(45, 15);
            label7.TabIndex = 32;
            label7.Text = "Địa Chỉ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(381, 63);
            label6.Name = "label6";
            label6.Size = new Size(27, 15);
            label6.TabIndex = 31;
            label6.Text = "SDT";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(53, 145);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 30;
            label5.Text = "Giới Tính";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 119);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 29;
            label4.Text = "Họ Tên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 90);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 28;
            label3.Text = "Ngày Sinh";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 63);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 27;
            label2.Text = "Mã Nhân Viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(287, 10);
            label1.Name = "label1";
            label1.Size = new Size(114, 27);
            label1.TabIndex = 26;
            label1.Text = "Nhân Viên";
            // 
            // dtNgayVaoLam
            // 
            dtNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtNgayVaoLam.Format = DateTimePickerFormat.Short;
            dtNgayVaoLam.Location = new Point(464, 142);
            dtNgayVaoLam.Name = "dtNgayVaoLam";
            dtNgayVaoLam.Size = new Size(153, 23);
            dtNgayVaoLam.TabIndex = 48;
            // 
            // FormNhanVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 458);
            Controls.Add(dtNgayVaoLam);
            Controls.Add(cbGioiTinhNV);
            Controls.Add(txtEmailNV);
            Controls.Add(txtDiaChiNV);
            Controls.Add(txtSDTNV);
            Controls.Add(txtHoTenNV);
            Controls.Add(txtMaNhanVien);
            Controls.Add(dtNgaySinhNV);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvNhanVien);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormNhanVien";
            Text = "FormNhanVien";
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbGioiTinhNV;
        private TextBox txtEmailNV;
        private TextBox txtDiaChiNV;
        private TextBox txtSDTNV;
        private TextBox txtHoTenNV;
        private TextBox txtMaNhanVien;
        private DateTimePicker dtNgaySinhNV;
        private Button btnThoat;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvNhanVien;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtNgayVaoLam;
    }
}