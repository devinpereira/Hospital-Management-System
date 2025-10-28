using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HospitalManagementSystem
{
    public partial class AppointmentCalendarForm : Form
    {
        public AppointmentCalendarForm()
        {
            InitializeComponent();
            monthCalendar1.DateChanged += monthCalendar1_DateChanged;
            LoadAppointments(DateTime.Today, DateTime.Today);
        }
        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            LoadAppointments(e.Start, e.End);
        }
        private void LoadAppointments(DateTime startDate, DateTime endDate)
        {
            using (MySqlConnection connection = new DatabaseConnection().GetConnection())
            {
                string query = "SELECT * FROM appointments WHERE DATE(date_created) BETWEEN @startDate AND @endDate";
                var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@startDate", startDate.Date);
                command.Parameters.AddWithValue("@endDate", endDate.Date);

                try
                {
                    connection.Open();
                    var adapter = new MySqlDataAdapter(command);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading appointments: {ex.Message}");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = monthCalendar1.SelectionStart;
            Appointment addAppointmentForm = new Appointment(selectedDate);
            addAppointmentForm.FormClosed += (s, args) => LoadAppointments(selectedDate, selectedDate);
            addAppointmentForm.ShowDialog();
        }



        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0]; // Get the selected row

                // Open the Appointment form and load the selected appointment data
                Appointment appointmentForm = new Appointment();
                appointmentForm.Show();
                appointmentForm.LoadAppointmentData(row); // Assuming LoadAppointmentData is implemented in Appointment
            }
        }





    }
}
