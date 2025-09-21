namespace QuanLySach
{
    partial class FormHoaDon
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
            txtMaHD = new TextBox();
            txtGhiChuHD = new TextBox();
            txtTongTienHD = new TextBox();
            dtNgayLapHD = new DateTimePicker();
            btnThoatHD = new Button();
            btnXoaHD = new Button();
            btnSuaHD = new Button();
            btnThemHD = new Button();
            dgvHoaDon = new DataGridView();
            txtMaNVHD = new TextBox();
            txtMaKHHD = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(292, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 27);
            label1.TabIndex = 0;
            label1.Text = "Hóa Đơn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 60);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã Hóa Đơn";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 93);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 2;
            label3.Text = "Mã Nhân Viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(71, 132);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 3;
            label4.Text = "Mã Khách Hàng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(356, 60);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 4;
            label5.Text = "Ngày Lập Hóa Đơn";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(356, 93);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 5;
            label6.Text = "Tồng Tiền";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(356, 132);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 6;
            label7.Text = "Ghi Chú";
            // 
            // txtMaHD
            // 
            txtMaHD.Location = new Point(185, 52);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.Size = new Size(143, 23);
            txtMaHD.TabIndex = 7;
            // 
            // txtGhiChuHD
            // 
            txtGhiChuHD.Location = new Point(473, 124);
            txtGhiChuHD.Name = "txtGhiChuHD";
            txtGhiChuHD.Size = new Size(167, 23);
            txtGhiChuHD.TabIndex = 10;
            // 
            // txtTongTienHD
            // 
            txtTongTienHD.Location = new Point(473, 85);
            txtTongTienHD.Name = "txtTongTienHD";
            txtTongTienHD.Size = new Size(167, 23);
            txtTongTienHD.TabIndex = 11;
            // 
            // dtNgayLapHD
            // 
            dtNgayLapHD.CustomFormat = "dd/MM/yyyy";
            dtNgayLapHD.Format = DateTimePickerFormat.Short;
            dtNgayLapHD.Location = new Point(473, 49);
            dtNgayLapHD.Name = "dtNgayLapHD";
            dtNgayLapHD.Size = new Size(200, 23);
            dtNgayLapHD.TabIndex = 12;
            // 
            // btnThoatHD
            // 
            btnThoatHD.Location = new Point(526, 407);
            btnThoatHD.Name = "btnThoatHD";
            btnThoatHD.Size = new Size(75, 22);
            btnThoatHD.TabIndex = 22;
            btnThoatHD.Text = "Thoát";
            btnThoatHD.UseVisualStyleBackColor = true;
            btnThoatHD.Click += btnThoatHD_Click;
            // 
            // btnXoaHD
            // 
            btnXoaHD.Location = new Point(357, 407);
            btnXoaHD.Name = "btnXoaHD";
            btnXoaHD.Size = new Size(75, 22);
            btnXoaHD.TabIndex = 21;
            btnXoaHD.Text = "Xóa";
            btnXoaHD.UseVisualStyleBackColor = true;
            // 
            // btnSuaHD
            // 
            btnSuaHD.Location = new Point(192, 407);
            btnSuaHD.Name = "btnSuaHD";
            btnSuaHD.Size = new Size(75, 22);
            btnSuaHD.TabIndex = 20;
            btnSuaHD.Text = "Sửa";
            btnSuaHD.UseVisualStyleBackColor = true;
            // 
            // btnThemHD
            // 
            btnThemHD.Location = new Point(38, 407);
            btnThemHD.Name = "btnThemHD";
            btnThemHD.Size = new Size(75, 22);
            btnThemHD.TabIndex = 19;
            btnThemHD.Text = "Thêm";
            btnThemHD.UseVisualStyleBackColor = true;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Location = new Point(16, 183);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.Size = new Size(666, 203);
            dgvHoaDon.TabIndex = 18;
            // 
            // txtMaNVHD
            // 
            txtMaNVHD.Location = new Point(185, 85);
            txtMaNVHD.Name = "txtMaNVHD";
            txtMaNVHD.Size = new Size(143, 23);
            txtMaNVHD.TabIndex = 23;
            // 
            // txtMaKHHD
            // 
            txtMaKHHD.Location = new Point(185, 124);
            txtMaKHHD.Name = "txtMaKHHD";
            txtMaKHHD.Size = new Size(143, 23);
            txtMaKHHD.TabIndex = 24;
            // 
            // FormHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 450);
            Controls.Add(txtMaKHHD);
            Controls.Add(txtMaNVHD);
            Controls.Add(btnThoatHD);
            Controls.Add(btnXoaHD);
            Controls.Add(btnSuaHD);
            Controls.Add(btnThemHD);
            Controls.Add(dgvHoaDon);
            Controls.Add(dtNgayLapHD);
            Controls.Add(txtTongTienHD);
            Controls.Add(txtGhiChuHD);
            Controls.Add(txtMaHD);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormHoaDon";
            Text = "FormHoaDon";
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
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
        private TextBox txtMaHD;
        private TextBox txtGhiChuHD;
        private TextBox txtTongTienHD;
        private DateTimePicker dtNgayLapHD;
        private Button btnThoatHD;
        private Button btnXoaHD;
        private Button btnSuaHD;
        private Button btnThemHD;
        private DataGridView dgvHoaDon;
        private TextBox txtMaNVHD;
        private TextBox txtMaKHHD;
    }
}