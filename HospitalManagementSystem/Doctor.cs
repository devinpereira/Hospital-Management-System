using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HospitalManagementSystem
{
    public partial class Doctor : Form
    {
        public class DoctorModel
        {
            public string doctorid { get; set; } = string.Empty; // Changed to string
            public string doctorname { get; set; } = string.Empty;
            public string speciality { get; set; } = string.Empty;
            public string phone { get; set; } = string.Empty; // Changed to string
            public string department { get; set; } = string.Empty;
        }

        public Doctor()
        {
            InitializeComponent();
        }

        public static List<DoctorModel> GetAllDoctors()
        {
            var doctors = new List<DoctorModel>();
            string query = "SELECT * FROM doctors";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        doctors.Add(new DoctorModel
                        {
                            doctorid = reader["doctorid"]?.ToString() ?? string.Empty, // Changed to string
                            doctorname = reader["doctorname"]?.ToString() ?? string.Empty,
                            speciality = reader["speciality"]?.ToString() ?? string.Empty,
                            phone = reader["phone"]?.ToString() ?? string.Empty, // Changed to string
                            department = reader["department"]?.ToString() ?? string.Empty
                        });
                    }
                }
            }
            return doctors;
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

            // Validate doctor ID format
            string doctorid = textBox1.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(doctorid, @"^dt\d{3}$"))
            {
                MessageBox.Show("Invalid Doctor ID. It should start with 'dt' followed by exactly three digits, e.g., 'dt001'.");
                return;
            }

            string doctorname = textBox2.Text;
            string speciality = textBox3.Text;

            // Validate phone number format
            string phone = textBox4.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{10}$"))
            {
                MessageBox.Show("Invalid Phone Number. It should contain exactly 10 digits.");
                return;
            }

            string department = textBox5.Text;

            string query = "INSERT INTO doctors(doctorid, doctorname, speciality, phone, department) VALUES (@doctorid, @doctorname, @speciality, @phone, @department)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@doctorid", doctorid);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@speciality", speciality);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@department", department);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Doctor added successfully");
                        DocotorData();
                    }
                    catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry error code
                    {
                        MessageBox.Show("A doctor with the same ID already exists.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
        }

        public void DocotorData()
        {
            string query = "SELECT * FROM doctors";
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
            string doctorid = textBox1.Text;

            // Validate doctor ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(doctorid, @"^dt\d{3}$"))
            {
                MessageBox.Show("Invalid Doctor ID. It should start with 'dt' followed by exactly three digits, e.g., 'dt001'.");
                return;
            }

            string doctorname = textBox2.Text;
            string speciality = textBox3.Text;

            // Validate phone number format
            string phone = textBox4.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{10}$"))
            {
                MessageBox.Show("Invalid Phone Number. It should contain exactly 10 digits.");
                return;
            }

            string department = textBox5.Text;

            string query = "UPDATE doctors SET doctorname=@doctorname, speciality=@speciality, phone=@phone, department=@department WHERE doctorid=@doctorid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@doctorid", doctorid);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@speciality", speciality);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@department", department);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Doctor updated successfully");
                        DocotorData();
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
            string doctorid = textBox1.Text;

            // Validate doctor ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(doctorid, @"^dt\d{3}$"))
            {
                MessageBox.Show("Invalid Doctor ID. It should start with 'dt' followed by exactly three digits, e.g., 'dt001'.");
                return;
            }

            // Show confirmation dialog
            DialogResult result = MessageBox.Show("Are you sure you want to delete this doctor?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM doctors WHERE doctorid=@doctorid";
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doctorid", doctorid);
                        cmd.ExecuteNonQuery();
                    }
                }
                DocotorData();
            }
        }

        private void Doctor_Load(object sender, EventArgs e)
        {
            DocotorData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        public static List<DoctorModel> SearchDoctors(string searchTerm)
        {
            var doctors = new List<DoctorModel>();
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                string query = @"SELECT * FROM doctors 
                        WHERE doctorname LIKE @search 
                        OR speciality LIKE @search
                        OR department LIKE @search";
                var command = new MySqlCommand(query, conn);
                command.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                try
                {
                    conn.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new DoctorModel
                            {
                                doctorid = reader["doctorid"]?.ToString() ?? string.Empty, // Changed to string
                                doctorname = reader["doctorname"]?.ToString() ?? string.Empty,
                                speciality = reader["speciality"]?.ToString() ?? string.Empty,
                                phone = reader["phone"]?.ToString() ?? string.Empty, // Changed to string
                                department = reader["department"]?.ToString() ?? string.Empty
                            });
                        }
                    }
                }
                catch { /* Log error */ }
            }
            return doctors;
        }

        public void LoadDoctorData(DataGridViewRow row)
        {
            textBox1.Text = row.Cells["doctorid"].Value.ToString();
            textBox2.Text = row.Cells["doctorname"].Value.ToString();
            textBox3.Text = row.Cells["speciality"].Value.ToString();
            textBox4.Text = row.Cells["phone"].Value.ToString();
            textBox5.Text = row.Cells["department"].Value.ToString();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                LoadDoctorData(row);
            }
        }
    }
}
