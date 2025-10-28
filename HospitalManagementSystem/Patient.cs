using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HospitalManagementSystem
{
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
        }

        public class PatientDataModel
        {
            public string patientid { get; set; } = string.Empty;
            public string patientname { get; set; } = string.Empty;
            public int age { get; set; }
            public string gender { get; set; } = string.Empty;
            public string address { get; set; } = string.Empty;
        }

        public static List<PatientDataModel> GetAllPatients()
        {
            var patients = new List<PatientDataModel>();
            string query = "SELECT * FROM patients";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        patients.Add(new PatientDataModel
                        {
                            patientid = reader["patientid"]?.ToString() ?? string.Empty, // Changed to string
                            patientname = reader["patientname"]?.ToString() ?? string.Empty,
                            age = Convert.ToInt32(reader["age"]),
                            gender = reader["gender"]?.ToString() ?? string.Empty,
                            address = reader["address"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return patients;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Validate patient ID format
            string patientid = textBox1.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(patientid, @"^pt\d{3}$"))
            {
                MessageBox.Show("Invalid Patient ID. It should start with 'pt' followed by exactly three digits, e.g., 'pt001'.");
                return;
            }

            string patientname = textBox2.Text;
            if (!int.TryParse(textBox3.Text, out int age))
            {
                MessageBox.Show("Invalid Age");
                return;
            }
            string gender = textBox4.Text;
            string address = textBox5.Text;

            string query = "INSERT INTO patients(patientid, patientname, age, gender, address) VALUES (@patientid, @patientname, @age, @gender, @address)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@patientid", patientid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@address", address);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Patient added successfully");
                        PatientData();
                    }
                    catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry error code
                    {
                        MessageBox.Show("A patient with the same ID already exists.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string patientid = textBox1.Text;

            // Validate patient ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(patientid, @"^pt\d{3}$"))
            {
                MessageBox.Show("Invalid Patient ID. It should start with 'pt' followed by exactly three digits, e.g., 'pt001'.");
                return;
            }

            string patientname = textBox2.Text;
            if (!int.TryParse(textBox3.Text, out int age))
            {
                MessageBox.Show("Invalid Age");
                return;
            }
            string gender = textBox4.Text;
            string address = textBox5.Text;

            string query = "UPDATE patients SET patientname=@patientname, age=@age, gender=@gender, address=@address WHERE patientid=@patientid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@patientid", patientid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@address", address);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Patient updated successfully");
                        PatientData();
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
            string patientid = textBox1.Text;

            // Validate patient ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(patientid, @"^pt\d{3}$"))
            {
                MessageBox.Show("Invalid Patient ID. It should start with 'pt' followed by exactly three digits, e.g., 'pt001'.");
                return;
            }

            // Show confirmation dialog
            DialogResult result = MessageBox.Show("Are you sure you want to delete this patient?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM patients WHERE patientid=@patientid";
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@patientid", patientid);
                        cmd.ExecuteNonQuery();
                    }
                }
                PatientData();
            }
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            PatientData();
        }

        private void PatientData()
        {
            string query = "SELECT * FROM patients";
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

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        public static List<PatientDataModel> SearchPatients(string searchTerm)
        {
            var patients = new List<PatientDataModel>();
            using (MySqlConnection connection = new DatabaseConnection().GetConnection())
            {
                string query = @"SELECT * FROM patients 
                        WHERE patientname LIKE @search 
                        OR address LIKE @search
                        OR patientid LIKE @search";
                var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                try
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            patients.Add(new PatientDataModel
                            {
                                patientid = reader["patientid"]?.ToString() ?? string.Empty, // Changed to string
                                patientname = reader["patientname"]?.ToString() ?? string.Empty,
                                age = Convert.ToInt32(reader["age"]),
                                gender = reader["gender"]?.ToString() ?? string.Empty,
                                address = reader["address"]?.ToString() ?? string.Empty
                            });
                        }
                    }
                }
                catch { /* Log error */ }
            }
            return patients;
        }

        public void LoadPatientData(DataGridViewRow row)
        {
            textBox1.Text = row.Cells["patientid"].Value.ToString();
            textBox2.Text = row.Cells["patientname"].Value.ToString();
            textBox3.Text = row.Cells["age"].Value.ToString();
            textBox4.Text = row.Cells["gender"].Value.ToString();
            textBox5.Text = row.Cells["address"].Value.ToString();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                LoadPatientData(row);
            }
        }
    }
}

