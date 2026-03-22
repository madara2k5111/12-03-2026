namespace _12_03_2026
{
    partial class fDoiMatKhau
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
            btnCapNhat = new Button();
            txbMatKhauMoi = new TextBox();
            label2 = new Label();
            txbMatKhauCu = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(121, 146);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 38);
            btnCapNhat.TabIndex = 9;
            btnCapNhat.TabStop = false;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // txbMatKhauMoi
            // 
            txbMatKhauMoi.Location = new Point(13, 100);
            txbMatKhauMoi.Name = "txbMatKhauMoi";
            txbMatKhauMoi.Size = new Size(330, 27);
            txbMatKhauMoi.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 77);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 7;
            label2.Text = "Mật Khẩu Mới";
            label2.Click += label2_Click;
            // 
            // txbMatKhauCu
            // 
            txbMatKhauCu.Location = new Point(13, 37);
            txbMatKhauCu.Name = "txbMatKhauCu";
            txbMatKhauCu.Size = new Size(330, 27);
            txbMatKhauCu.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 14);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 5;
            label1.Text = "Mật Khẩu Cũ";
            // 
            // fDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(361, 197);
            Controls.Add(btnCapNhat);
            Controls.Add(txbMatKhauMoi);
            Controls.Add(label2);
            Controls.Add(txbMatKhauCu);
            Controls.Add(label1);
            Name = "fDoiMatKhau";
            Text = "Đổi Mật Khẩu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCapNhat;
        private TextBox txbMatKhauMoi;
        private Label label2;
        private TextBox txbMatKhauCu;
        private Label label1;
    }
}