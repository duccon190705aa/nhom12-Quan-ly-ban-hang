namespace QuanLySach
{
    partial class FormPhieuNhap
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
            txtMaPN = new TextBox();
            txtMaNVPN = new TextBox();
            txtTongTienNhap = new TextBox();
            txtGhiChuPN = new TextBox();
            btnThoatPN = new Button();
            btnXoaPN = new Button();
            btnSuaPN = new Button();
            btnThemPN = new Button();
            dgvPhieuNhap = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(278, 9);
            label1.Name = "label1";
            label1.Size = new Size(125, 27);
            label1.TabIndex = 0;
            label1.Text = "Phiếu Nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 61);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã Phiếu Nhập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 90);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 2;
            label3.Text = "Mã Nhân Viên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(56, 119);
            label4.Name = "label4";
            label4.Size = new Size(93, 15);
            label4.TabIndex = 3;
            label4.Text = "Tổng Tiền Nhập";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(60, 148);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 4;
            label5.Text = "Ghi Chú";
            // 
            // txtMaPN
            // 
            txtMaPN.Location = new Point(171, 53);
            txtMaPN.Name = "txtMaPN";
            txtMaPN.Size = new Size(164, 23);
            txtMaPN.TabIndex = 5;
            // 
            // txtMaNVPN
            // 
            txtMaNVPN.Location = new Point(171, 82);
            txtMaNVPN.Name = "txtMaNVPN";
            txtMaNVPN.Size = new Size(164, 23);
            txtMaNVPN.TabIndex = 6;
            // 
            // txtTongTienNhap
            // 
            txtTongTienNhap.Location = new Point(171, 111);
            txtTongTienNhap.Name = "txtTongTienNhap";
            txtTongTienNhap.Size = new Size(164, 23);
            txtTongTienNhap.TabIndex = 7;
            // 
            // txtGhiChuPN
            // 
            txtGhiChuPN.Location = new Point(171, 140);
            txtGhiChuPN.Name = "txtGhiChuPN";
            txtGhiChuPN.Size = new Size(164, 23);
            txtGhiChuPN.TabIndex = 8;
            // 
            // btnThoatPN
            // 
            btnThoatPN.Location = new Point(522, 414);
            btnThoatPN.Name = "btnThoatPN";
            btnThoatPN.Size = new Size(75, 22);
            btnThoatPN.TabIndex = 27;
            btnThoatPN.Text = "Thoát";
            btnThoatPN.UseVisualStyleBackColor = true;
            btnThoatPN.Click += btnThoatPN_Click;
            // 
            // btnXoaPN
            // 
            btnXoaPN.Location = new Point(353, 414);
            btnXoaPN.Name = "btnXoaPN";
            btnXoaPN.Size = new Size(75, 22);
            btnXoaPN.TabIndex = 26;
            btnXoaPN.Text = "Xóa";
            btnXoaPN.UseVisualStyleBackColor = true;
            // 
            // btnSuaPN
            // 
            btnSuaPN.Location = new Point(188, 414);
            btnSuaPN.Name = "btnSuaPN";
            btnSuaPN.Size = new Size(75, 22);
            btnSuaPN.TabIndex = 25;
            btnSuaPN.Text = "Sửa";
            btnSuaPN.UseVisualStyleBackColor = true;
            // 
            // btnThemPN
            // 
            btnThemPN.Location = new Point(34, 414);
            btnThemPN.Name = "btnThemPN";
            btnThemPN.Size = new Size(75, 22);
            btnThemPN.TabIndex = 24;
            btnThemPN.Text = "Thêm";
            btnThemPN.UseVisualStyleBackColor = true;
            // 
            // dgvPhieuNhap
            // 
            dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuNhap.Location = new Point(12, 190);
            dgvPhieuNhap.Name = "dgvPhieuNhap";
            dgvPhieuNhap.Size = new Size(666, 203);
            dgvPhieuNhap.TabIndex = 23;
            // 
            // FormPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 472);
            Controls.Add(btnThoatPN);
            Controls.Add(btnXoaPN);
            Controls.Add(btnSuaPN);
            Controls.Add(btnThemPN);
            Controls.Add(dgvPhieuNhap);
            Controls.Add(txtGhiChuPN);
            Controls.Add(txtTongTienNhap);
            Controls.Add(txtMaNVPN);
            Controls.Add(txtMaPN);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormPhieuNhap";
            Text = "FormPhieuNhap";
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMaPN;
        private TextBox txtMaNVPN;
        private TextBox txtTongTienNhap;
        private TextBox txtGhiChuPN;
        private Button btnThoatPN;
        private Button btnXoaPN;
        private Button btnSuaPN;
        private Button btnThemPN;
        private DataGridView dgvPhieuNhap;
    }
}