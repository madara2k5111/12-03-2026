using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _12_03_2026
{
    public partial class fSinhVien : Form
    {
        List<SinhVien> dsSinhVien = new List<SinhVien>();

        public fSinhVien()
        {
            InitializeComponent();
            dataGridView1.Font = new Font("Arial", 14);
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowTemplate.Height = 40;
        }

        private void SinhVien_Load(object sender, EventArgs e)
        {
            dsSinhVien.Add(new SinhVien { MaSV = "SV01", HoTen = "Nguyen Van A", NgaySinh = new DateTime(2004, 1, 1), Lop = "CNTT1" });
            dsSinhVien.Add(new SinhVien { MaSV = "SV02", HoTen = "Tran Thi B", NgaySinh = new DateTime(2004, 2, 10), Lop = "CNTT2" });

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dsSinhVien;
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void MSSV_Click(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dsSinhVien;
        }

        private void đăngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void quảnLýKhoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyKhoa f = new fQuanLyKhoa();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyLop f = new fQuanLyLop();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new fDoiMatKhau().ShowDialog();
        }

        private void quảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fQuanLyTaiKhoan f = new fQuanLyTaiKhoan();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}