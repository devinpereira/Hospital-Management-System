using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HospitalManagementSystem
{
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            BillData();
        }

        private void BillData()
        {
            string query = "SELECT * FROM bills";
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

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Validate Bill ID format
            string bid = textBox1.Text;
            if (!System.Text.RegularExpressions.Regex.IsMatch(bid, @"^bl\d{3}$"))
            {
                MessageBox.Show("Invalid Bill ID. It should start with 'bl' followed by exactly three digits, e.g., 'bl001'.");
                return;
            }

            string patientname = textBox2.Text;
            if (!decimal.TryParse(textBox3.Text, out decimal amount))
            {
                MessageBox.Show("Invalid Amount");
                return;
            }
            string status = textBox4.Text;

            string query = "INSERT INTO bills(bid, patientname, amount, status) VALUES (@bid, @patientname, @amount, @status)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bid", bid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@status", status);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Bill added successfully");
                        BillData();
                    }
                    catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry error code
                    {
                        MessageBox.Show("A bill with the same ID already exists.");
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
            string bid = textBox1.Text;

            // Validate Bill ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(bid, @"^bl\d{3}$"))
            {
                MessageBox.Show("Invalid Bill ID. It should start with 'bl' followed by exactly three digits, e.g., 'bl001'.");
                return;
            }

            string patientname = textBox2.Text;
            if (!decimal.TryParse(textBox3.Text, out decimal amount))
            {
                MessageBox.Show("Invalid Amount");
                return;
            }
            string status = textBox4.Text;

            string query = "UPDATE bills SET patientname=@patientname, amount=@amount, status=@status WHERE bid=@bid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bid", bid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@status", status);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Bill updated successfully");
                        BillData();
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
            string bid = textBox1.Text;

            // Validate Bill ID format
            if (!System.Text.RegularExpressions.Regex.IsMatch(bid, @"^bl\d{3}$"))
            {
                MessageBox.Show("Invalid Bill ID. It should start with 'bl' followed by exactly three digits, e.g., 'bl001'.");
                return;
            }

            string query = "DELETE FROM bills WHERE bid=@bid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@bid", bid);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Bill deleted successfully");
                        BillData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}");
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            BillData();
        }

        public static DataTable SearchBills(string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT * FROM bills 
                             WHERE bid LIKE @search 
                             OR patientname LIKE @search
                             OR amount LIKE @search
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

        public void LoadBillData(DataGridViewRow row)
        {
            textBox1.Text = row.Cells["bid"].Value.ToString();
            textBox2.Text = row.Cells["patientname"].Value.ToString();
            textBox3.Text = row.Cells["amount"].Value.ToString();
            textBox4.Text = row.Cells["status"].Value.ToString();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                LoadBillData(row);
            }
        }
    }
}

