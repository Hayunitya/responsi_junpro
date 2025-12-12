using Npgsql;
using System.Data;

namespace responsi
{
    public partial class Form1 : Form
    {
        private NpgsqlConnection conn;
        public Form1()
        {
            InitializeComponent();
        }

        string connstring = "Host=localhost; Port=5432; Username=postgres; Password=informatika; Database=responsi_db";
        public DataTable dt;
        public static NpgsqlCommand cmd;
        private string sql = null;
        private DataGridViewRow r;
        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new NpgsqlConnection(connstring);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                dgvData.DataSource = null;
                sql = "select * form select_dev()";
                cmd = new NpgsqlCommand(sql, conn);
                dt = new DataTable();
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                dgvData.DataSource = dt;
                conn.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "FAIL!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_insert_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                sql = "select * from select_dev(:_nama_dev,:_fitur_selesai,:_jumlah_bug";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_nama_dev", txt_nama.Text);
                cmd.Parameters.AddWithValue("_fitur_selesai", txt_fitur.Text);
                cmd.Parameters.AddWithValue("_jumlah_bug", txt_bug.Text);
                int result = Convert.ToInt32(cmd.ExecuteScalar());
                if (result == 1)
                {
                    MessageBox.Show("Data Users Berhasi diinputkan", "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    conn.Close();
                    btnLoad.PerformClick();
                    txt_nama.Text = null;
                    txt_fitur.Text = null;
                    txt_bug.Text = null;

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "FAIL!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
        }

        private void cb_kontrak_Click(object sender, EventArgs e)
        {
        }

        private void cb_proyek_Click(object sender, EventArgs e)
        {
        }
    }
}
