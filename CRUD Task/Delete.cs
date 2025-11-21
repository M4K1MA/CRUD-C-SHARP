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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CRUD_Task
{
    public partial class Deletecs : Form
    {
        private readonly string connStr = "Data Source=DESKTOP-PALC3VU\\SQLEXPRESS; Initial Catalog=db_SMKN1JKT; Integrated Security=True; Encrypt=False";
        public void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tb_xirpl", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
            }
        }
        public Deletecs()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void heading_Click(object sender, EventArgs e)
        {

        }

        private void Deletecs_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Masukkan NIS yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string message = $"Apakah Anda yakin ingin menghapus data?";
                    var result = MessageBox.Show(message, "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        string deleteQuery = "DELETE FROM tb_xirpl WHERE NIS = @nis";
                        using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, con))
                        {
                            deleteCmd.Parameters.AddWithValue("@nis", textBox1.Text.Trim());
                            int rows = deleteCmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                groupBox1.Text = "Data Siswa";
                                groupBox1.ForeColor = Color.Black;
                                label4.Text = " ";
                                MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadData();
                            }
                            else
                            {
                                MessageBox.Show("Hapus gagal: tidak ada baris yang dihapus.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            using(SqlConnection sqlCon = new SqlConnection(connStr))
            {
                sqlCon.Open();
                string queryCon = "Select * FROM tb_xirpl WHERE NIS = @nis";
                using (SqlCommand sqlCmd = new SqlCommand(queryCon, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@nis", textBox1.Text.Trim());
                    using(SqlDataReader dr = sqlCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            groupBox1.Text = "Data ditemukan";
                            groupBox1.ForeColor = Color.Green;
                            string nama = dr.GetString(dr.GetOrdinal("Nama"));
                            string kelas = dr.GetString(dr.GetOrdinal("Kelas"));
                            string telepon = dr.GetString(dr.GetOrdinal("Telepon"));
                            string absen = dr.GetInt32(dr.GetOrdinal("Absen")).ToString();
                            string lahir = dr.GetDateTime(dr.GetOrdinal("lahir")).ToString("dd-MM-yyyy");
                            string kelamin = dr.GetString(dr.GetOrdinal("kelamin"));
                            string agama = dr.GetString(dr.GetOrdinal("agama"));
                            label4.Text = $"Absen: {absen}\nNama: {nama}\nNIS: {textBox1.Text}\nKelas: {kelas}\nTelepon: {telepon}\nTanggal Lahir: {lahir}\nJenis Kelamin: {kelamin}\nAgama: {agama}";
                        }
                        else
                        {
                            groupBox1.Text = "Data tidak ditemukan";
                            label4.Text = " ";
                            groupBox1.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
