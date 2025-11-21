using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CRUD_Task
{
    public partial class Form1 : Form
    {
        private readonly string connStr = "Data Source=DESKTOP-PALC3VU\\SQLEXPRESS; Initial Catalog=db_SMKN1JKT; Integrated Security=True; Encrypt=False";

        public Form1()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            Color bordercolor = Color.White;
            int borderwidth = 2;

        }

        public void LoadData()
        {
            using(SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tb_xirpl", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Nama dan NIS wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = "INSERT INTO tb_xirpl (Nama, NIS, Kelas, Telepon, lahir, kelamin, agama) VALUES (@nama, @nis, @kelas, @telepon, @lahir, @kelamin, @agama)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@nama", SqlDbType.NVarChar, 100).Value = textBox2.Text.Trim();
                        cmd.Parameters.Add("@nis", SqlDbType.NVarChar, 50).Value = textBox3.Text.Trim();
                        cmd.Parameters.Add("@kelas", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(textBox4.Text) ? (object)DBNull.Value : textBox4.Text.Trim();
                        cmd.Parameters.Add("@telepon", SqlDbType.NVarChar, 20).Value = string.IsNullOrWhiteSpace(textBox5.Text) ? (object)DBNull.Value : textBox5.Text.Trim();
                        cmd.Parameters.Add("@lahir", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(dateTimePicker1.Text) ? (object)DBNull.Value : dateTimePicker1.Value.Date;
                        cmd.Parameters.Add("@kelamin", SqlDbType.Char, 1).Value = string.IsNullOrWhiteSpace(comboBox1.Text) ? (object)DBNull.Value : comboBox1.Text.Substring(0,1);
                        cmd.Parameters.Add("@agama", SqlDbType.Char, 1).Value = string.IsNullOrWhiteSpace(comboBox2.Text) ? (object)DBNull.Value : comboBox2.Text.Substring(0,1);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows <= 0)
                        {
                            MessageBox.Show("Insert gagal: tidak ada baris yang ditambahkan.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                MessageBox.Show("Data Berhasil Ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox2.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Update updateForm = new Update();
            updateForm.ShowDialog();
            LoadData();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Deletecs deleteForm = new Deletecs();
            deleteForm.ShowDialog();
            LoadData();
            this.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Apakah Anda yakin ingin keluar dari aplikasi?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
                Application.Exit();
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
