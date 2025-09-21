namespace QuanLySach
{
    partial class FormChiTietPhieuNhap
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
            txtMaCTPN = new TextBox();
            txtMaSachCTPN = new TextBox();
            txtSoLuongCTPN = new TextBox();
            txtGiaNhapCTPN = new TextBox();
            txtGhiChuCTPN = new TextBox();
            btnThoatCTPN = new Button();
            btnXoaCTPN = new Button();
            btnSuaCTPN = new Button();
            btnThemCTPN = new Button();
            dgvCTPhieuNhap = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCTPhieuNhap).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(255, 9);
            label1.Name = "label1";
            label1.Size = new Size(208, 27);
            label1.TabIndex = 0;
            label1.Text = "Chi Tiết Phiếu Nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 69);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã Phiếu Nhập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(63, 99);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 2;
            label3.Text = "Mã Sách";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(63, 129);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 3;
            label4.Text = "Số Lượng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(393, 69);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 4;
            label5.Text = "Giá Nhập";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(393, 99);
            label6.Name = "label6";
            label6.Size = new Size(50, 15);
            label6.TabIndex = 5;
            label6.Text = "Ghi Chú";
            // 
            // txtMaCTPN
            // 
            txtMaCTPN.Location = new Point(172, 61);
            txtMaCTPN.Name = "txtMaCTPN";
            txtMaCTPN.Size = new Size(170, 23);
            txtMaCTPN.TabIndex = 6;
            // 
            // txtMaSachCTPN
            // 
            txtMaSachCTPN.Location = new Point(172, 91);
            txtMaSachCTPN.Name = "txtMaSachCTPN";
            txtMaSachCTPN.Size = new Size(170, 23);
            txtMaSachCTPN.TabIndex = 7;
            // 
            // txtSoLuongCTPN
            // 
            txtSoLuongCTPN.Location = new Point(172, 121);
            txtSoLuongCTPN.Name = "txtSoLuongCTPN";
            txtSoLuongCTPN.Size = new Size(170, 23);
            txtSoLuongCTPN.TabIndex = 8;
            // 
            // txtGiaNhapCTPN
            // 
            txtGiaNhapCTPN.Location = new Point(465, 61);
            txtGiaNhapCTPN.Name = "txtGiaNhapCTPN";
            txtGiaNhapCTPN.Size = new Size(170, 23);
            txtGiaNhapCTPN.TabIndex = 9;
            // 
            // txtGhiChuCTPN
            // 
            txtGhiChuCTPN.Location = new Point(465, 91);
            txtGhiChuCTPN.Name = "txtGhiChuCTPN";
            txtGhiChuCTPN.Size = new Size(170, 23);
            txtGhiChuCTPN.TabIndex = 10;
            // 
            // btnThoatCTPN
            // 
            btnThoatCTPN.Location = new Point(532, 395);
            btnThoatCTPN.Name = "btnThoatCTPN";
            btnThoatCTPN.Size = new Size(75, 22);
            btnThoatCTPN.TabIndex = 32;
            btnThoatCTPN.Text = "Thoát";
            btnThoatCTPN.UseVisualStyleBackColor = true;
            btnThoatCTPN.Click += btnThoatCTPN_Click;
            // 
            // btnXoaCTPN
            // 
            btnXoaCTPN.Location = new Point(363, 395);
            btnXoaCTPN.Name = "btnXoaCTPN";
            btnXoaCTPN.Size = new Size(75, 22);
            btnXoaCTPN.TabIndex = 31;
            btnXoaCTPN.Text = "Xóa";
            btnXoaCTPN.UseVisualStyleBackColor = true;
            // 
            // btnSuaCTPN
            // 
            btnSuaCTPN.Location = new Point(198, 395);
            btnSuaCTPN.Name = "btnSuaCTPN";
            btnSuaCTPN.Size = new Size(75, 22);
            btnSuaCTPN.TabIndex = 30;
            btnSuaCTPN.Text = "Sửa";
            btnSuaCTPN.UseVisualStyleBackColor = true;
            // 
            // btnThemCTPN
            // 
            btnThemCTPN.Location = new Point(44, 395);
            btnThemCTPN.Name = "btnThemCTPN";
            btnThemCTPN.Size = new Size(75, 22);
            btnThemCTPN.TabIndex = 29;
            btnThemCTPN.Text = "Thêm";
            btnThemCTPN.UseVisualStyleBackColor = true;
            // 
            // dgvCTPhieuNhap
            // 
            dgvCTPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCTPhieuNhap.Location = new Point(22, 171);
            dgvCTPhieuNhap.Name = "dgvCTPhieuNhap";
            dgvCTPhieuNhap.Size = new Size(666, 203);
            dgvCTPhieuNhap.TabIndex = 28;
            // 
            // FormChiTietPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 443);
            Controls.Add(btnThoatCTPN);
            Controls.Add(btnXoaCTPN);
            Controls.Add(btnSuaCTPN);
            Controls.Add(btnThemCTPN);
            Controls.Add(dgvCTPhieuNhap);
            Controls.Add(txtGhiChuCTPN);
            Controls.Add(txtGiaNhapCTPN);
            Controls.Add(txtSoLuongCTPN);
            Controls.Add(txtMaSachCTPN);
            Controls.Add(txtMaCTPN);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormChiTietPhieuNhap";
            Text = "FormChiTietPhieuNhap";
            ((System.ComponentModel.ISupportInitialize)dgvCTPhieuNhap).EndInit();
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
        private TextBox txtMaCTPN;
        private TextBox txtMaSachCTPN;
        private TextBox txtSoLuongCTPN;
        private TextBox txtGiaNhapCTPN;
        private TextBox txtGhiChuCTPN;
        private Button btnThoatCTPN;
        private Button btnXoaCTPN;
        private Button btnSuaCTPN;
        private Button btnThemCTPN;
        private DataGridView dgvCTPhieuNhap;
    }
}