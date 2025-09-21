namespace QuanLySach
{
    partial class FormLoaiSach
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
            txtMaLoaiSach = new TextBox();
            txtTenLoaiSach = new TextBox();
            txtGhiChu = new TextBox();
            btnThoat = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dgvLoaiSach = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSach).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(281, 9);
            label1.Name = "label1";
            label1.Size = new Size(108, 27);
            label1.TabIndex = 0;
            label1.Text = "Loại Sách";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 78);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 1;
            label2.Text = "Mã Loại Sách";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(64, 108);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 2;
            label3.Text = "Tên Loại Sách";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 136);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 3;
            label4.Text = "Ghi Chú";
            // 
            // txtMaLoaiSach
            // 
            txtMaLoaiSach.Location = new Point(168, 70);
            txtMaLoaiSach.Name = "txtMaLoaiSach";
            txtMaLoaiSach.Size = new Size(165, 23);
            txtMaLoaiSach.TabIndex = 4;
            // 
            // txtTenLoaiSach
            // 
            txtTenLoaiSach.Location = new Point(168, 100);
            txtTenLoaiSach.Name = "txtTenLoaiSach";
            txtTenLoaiSach.Size = new Size(165, 23);
            txtTenLoaiSach.TabIndex = 5;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(168, 128);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(165, 23);
            txtGhiChu.TabIndex = 6;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(535, 395);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 17;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(366, 395);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(201, 395);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 23);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(47, 395);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dgvLoaiSach
            // 
            dgvLoaiSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiSach.Location = new Point(23, 173);
            dgvLoaiSach.Name = "dgvLoaiSach";
            dgvLoaiSach.Size = new Size(666, 190);
            dgvLoaiSach.TabIndex = 13;
            // 
            // FormLoaiSach
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(725, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dgvLoaiSach);
            Controls.Add(txtGhiChu);
            Controls.Add(txtTenLoaiSach);
            Controls.Add(txtMaLoaiSach);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormLoaiSach";
            ((System.ComponentModel.ISupportInitialize)dgvLoaiSach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMaLoaiSach;
        private TextBox txtTenLoaiSach;
        private TextBox txtGhiChu;
        private Button btnThoat;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvLoaiSach;
    }
}