using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace HospitalManagementSystem
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            CountPatients();
            CountDoctors();
            CountAppointments();
            AppointmentData();
        }

        private void CountPatients()
        {
            int count = 0;
            string query = "SELECT COUNT(*) FROM patients";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            ptcCount.Text = count.ToString();
        }

        private void CountDoctors()
        {
            int count = 0;
            string query = "SELECT COUNT(*) FROM doctors";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            dctCount.Text = count.ToString();
        }

        private void CountAppointments()
        {
            int count = 0;
            string query = "SELECT COUNT(*) FROM appointments";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }
            aptCount.Text = count.ToString();
        }

        private void AppointmentData()
        {
            string query = "SELECT * FROM appointments WHERE date_created >= @currentDate";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@currentDate", DateTime.Today.ToString("yyyy-MM-dd"));

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }


        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];

                Appointment appointmentForm = new Appointment();
                appointmentForm.Show();
                this.Hide();
                appointmentForm.LoadAppointmentData(row);
            }
        }

    }
}
