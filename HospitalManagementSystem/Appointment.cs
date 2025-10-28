using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HospitalManagementSystem
{
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }

        public Appointment(DateTime date)
        {
            InitializeComponent();
            dateTimePicker1.Value = date;
        }
        
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
               string.IsNullOrWhiteSpace(textBox2.Text) ||
               string.IsNullOrWhiteSpace(textBox3.Text) ||
               string.IsNullOrWhiteSpace(dateTimePicker1.Text) ||
               string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Validate Appointment ID format
            string aid = textBox1.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(aid, @"^apt\d{3}$"))
            {
                MessageBox.Show("Invalid Appointment ID. It should start with 'apt' followed by exactly three digits, e.g., 'apt001'.");
                return;
            }

            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string date_created = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string status = textBox5.Text;

            string query = "INSERT INTO appointments(aid, patientname, doctorname, date_created, status) " +
                "VALUES (@aid, @patientname, @doctorname, @date_created, @status)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@aid", aid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@date_created", date_created);
                    cmd.Parameters.AddWithValue("@status", status);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Appointment added successfully");
                        AppointmentData();
                    }
                    catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry error code
                    {
                        MessageBox.Show("An appointment with the same ID already exists.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            AppointmentData();
        }

        private void AppointmentData()
        {
            string query = "SELECT * FROM appointments";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string aid = textBox1.Text;

            // Validate Appointment ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(aid, @"^apt\d{3}$"))
            {
                MessageBox.Show("Invalid Appointment ID. It should start with 'apt' followed by exactly three digits, e.g., 'apt001'.");
                return;
            }

            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string date_created = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string status = textBox5.Text;

            string query = "UPDATE appointments SET patientname=@patientname, doctorname=@doctorname, date_created=@date_created, status=@status WHERE aid=@aid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@aid", aid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@date_created", date_created);
                    cmd.Parameters.AddWithValue("@status", status);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Appointment updated successfully");
                        AppointmentData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string aid = textBox1.Text;

            // Validate Appointment ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(aid, @"^apt\d{3}$"))
            {
                MessageBox.Show("Invalid Appointment ID. It should start with 'apt' followed by exactly three digits, e.g., 'apt001'.");
                return;
            }

            // Show confirmation dialog
            DialogResult result = MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM appointments WHERE aid=@aid";
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);
                        cmd.ExecuteNonQuery();
                    }
                }
                AppointmentData();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            textBox5.Text = "";
        }

        public static DataTable SearchAppointments(string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT * FROM appointments 
                     WHERE aid LIKE @search 
                     OR patientname LIKE @search
                     OR doctorname LIKE @search
                     OR date_created LIKE @search
                     OR status LIKE @search";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                    try
                    {
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
            return dt;
        }

        public void LoadAppointmentData(DataGridViewRow row)
        {
            textBox1.Text = row.Cells["aid"].Value.ToString();
            textBox2.Text = row.Cells["patientname"].Value.ToString();
            textBox3.Text = row.Cells["doctorname"].Value.ToString();
            dateTimePicker1.Value = Convert.ToDateTime(row.Cells["date_created"].Value);
            textBox5.Text = row.Cells["status"].Value.ToString();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                LoadAppointmentData(row);
            }
        }
    }
}

