namespace _12_03_2026
{
    partial class fQuanLyKhoa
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
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            txbTenKhoa = new TextBox();
            txbMaKhoa = new TextBox();
            txbID = new TextBox();
            btnCapNhat = new Button();
            dgvKhoa = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(530, 211);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 22;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(310, 211);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 20;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(96, 211);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 19;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(txbTenKhoa);
            panel2.Controls.Add(txbMaKhoa);
            panel2.Controls.Add(txbID);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(775, 125);
            panel2.TabIndex = 24;
            panel2.Paint += panel2_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(466, 19);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 26;
            label3.Text = "Tên Khoa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(181, 18);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 25;
            label2.Text = "Mã Khoa";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 19);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 24;
            label1.Text = "ID";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(338, 76);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 23;
            button1.Text = "Xóa";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(504, 76);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 22;
            button2.Text = "Cập Nhật DS";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(171, 76);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 21;
            button3.Text = "Sửa";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(22, 76);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 20;
            button4.Text = "Thêm";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // txbTenKhoa
            // 
            txbTenKhoa.Location = new Point(542, 15);
            txbTenKhoa.Name = "txbTenKhoa";
            txbTenKhoa.Size = new Size(225, 27);
            txbTenKhoa.TabIndex = 4;
            // 
            // txbMaKhoa
            // 
            txbMaKhoa.Location = new Point(255, 15);
            txbMaKhoa.Name = "txbMaKhoa";
            txbMaKhoa.Size = new Size(166, 27);
            txbMaKhoa.TabIndex = 3;
            // 
            // txbID
            // 
            txbID.Location = new Point(42, 16);
            txbID.Name = "txbID";
            txbID.Size = new Size(73, 27);
            txbID.TabIndex = 2;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(790, 176);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 29);
            btnCapNhat.TabIndex = 21;
            btnCapNhat.Text = "Cập Nhật DS";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToResizeColumns = false;
            dgvKhoa.AllowUserToResizeRows = false;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvKhoa.Location = new Point(0, 128);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.RowTemplate.Height = 30;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(775, 458);
            dgvKhoa.TabIndex = 0;
            dgvKhoa.TabStop = false;
            // 
            // Column1
            // 
            Column1.HeaderText = "ID";
            Column1.MinimumWidth = 7;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Mã Khoa";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Tên Khoa";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 245;
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvKhoa);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(775, 589);
            panel1.TabIndex = 23;
            // 
            // fQuanLyKhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 589);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Name = "fQuanLyKhoa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "fQuanLyKhoa";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Panel panel2;
        private Button btnCapNhat;
        private DataGridView dgvKhoa;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Panel panel1;
        private TextBox txbID;
        private TextBox txbTenKhoa;
        private TextBox txbMaKhoa;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}