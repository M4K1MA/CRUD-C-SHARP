using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_Task
{
    public partial class Update : Form
    {

        string conn = "Data Source=DESKTOP-PALC3VU\\SQLEXPRESS; Initial Catalog=db_SMKN1JKT; Integrated Security=True; Encrypt=False";
        bool isUpdating = false;
        string oldNama = "", oldKelas = "", oldTelp = "", oldAbsen = "", oldNis = "", oldLahir = "", oldKelamin = "", oldAgama = "";
        private void dataBases()
        {
            using(SqlConnection sqlCon = new SqlConnection(conn))
            {
                string query = "SELECT * FROM tb_xirpl";
                using(SqlCommand con = new SqlCommand(query, sqlCon))
                {
                    using(SqlDataAdapter da = new SqlDataAdapter(con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                    }
                }
            }
        }
        public Update()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Update_Load(object sender, EventArgs e)
        {
            dataBases();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void UpdateQuery(){
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Masukkan NIS yang ingin diupdate!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                string selectQuery = "SELECT NIS, Absen, Nama, Kelas, Telepon, lahir, kelamin, agama FROM tb_xirpl WHERE NIS = @nis";

                using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                {
                    selectCmd.Parameters.AddWithValue("@nis", textBox1.Text);
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isUpdating = true;
                            oldAbsen = reader["Absen"].ToString();
                            oldNama = reader["Nama"].ToString();
                            oldKelas = reader["Kelas"].ToString();
                            oldTelp = reader["Telepon"].ToString();
                            oldNis = reader["NIS"].ToString();
                            DateTime oldLahir  = Convert.ToDateTime(reader["lahir"]);
                            oldKelamin = reader["kelamin"].ToString();
                            oldAgama = reader["agama"].ToString();


                            textBox3.Text = oldNama;
                            textBox3.Enabled = true;
                            textBox4.Text = oldNis;
                            textBox4.Enabled = true;
                            textBox5.Text = oldKelas;
                            textBox5.Enabled = true;
                            label3.Enabled = true;
                            textBox6.Text = oldTelp;
                            textBox6.Enabled = true;
                            textBox8.Text = oldKelamin;
                            textBox8.Enabled = true;
                            textBox9.Text = oldAgama;
                            textBox9.Enabled = true;
                            dateTimePicker1.Value = oldLahir;
                            dateTimePicker1.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("Data dengan NIS tersebut tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            textBox2.Text = null;
                            textBox2.Enabled = false;
                            textBox3.Text = null;
                            textBox3.Enabled = false;
                            textBox4.Text = null;
                            textBox4.Enabled = false;
                            textBox5.Text = null;
                            textBox5.Enabled = false;
                            label3.Enabled = false;
                            textBox6.Text = null;
                            textBox6.Enabled = false;
                            textBox8.Text = null;
                            textBox8.Enabled = false;
                            textBox9.Text = null;
                            textBox9.Enabled = false;
                            dateTimePicker1.Value = DateTime.Now;
                            dateTimePicker1.Enabled = false;
                            return;
                        }
                    }
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            UpdateQuery();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (!isUpdating)
            {
                MessageBox.Show("Silakan cari NIS terlebih dahulu sebelum mengupdate data.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                using(SqlConnection sqlCon = new SqlConnection(conn))
                {
                    sqlCon.Open();
                    string updateQuery = "UPDATE tb_xirpl SET Nama = @nama, Kelas = @kelas, Telepon = @telepon, NIS = @nis, lahir = @lahir, kelamin = @kelamin, agama = @agama WHERE Nama = @nama";
                    using(SqlCommand updateCmd = new SqlCommand(updateQuery, sqlCon))
                    {
                        updateCmd.Parameters.AddWithValue("@nama", string.IsNullOrWhiteSpace(textBox3.Text) ? oldNama : textBox3.Text);
                        updateCmd.Parameters.AddWithValue("@nis", string.IsNullOrWhiteSpace(textBox4.Text) ? oldNis : textBox4.Text);
                        updateCmd.Parameters.AddWithValue("@kelas", string.IsNullOrWhiteSpace(textBox5.Text) ? oldKelas : textBox5.Text);
                        updateCmd.Parameters.AddWithValue("@telepon", string.IsNullOrWhiteSpace(textBox6.Text) ? oldTelp : textBox6.Text);
                        updateCmd.Parameters.AddWithValue("@lahir", string.IsNullOrWhiteSpace(dateTimePicker1.Text) ? oldNama : dateTimePicker1.Value.ToString());
                        updateCmd.Parameters.AddWithValue("@kelamin", string.IsNullOrWhiteSpace(textBox8.Text) ? oldKelamin : textBox8.Text);
                        updateCmd.Parameters.AddWithValue("@agama", string.IsNullOrWhiteSpace(textBox9.Text) ? oldAgama : textBox9.Text);


                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Data berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Update gagal: tidak ada baris yang diubah.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
