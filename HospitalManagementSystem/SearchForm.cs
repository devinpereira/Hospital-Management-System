using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            cmbSearchType.Items.AddRange(new[] { "Patients", "Doctors","Appointments","Medical Records","Bills" });
            cmbSearchType.SelectedIndex = 0;
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string searchTerm = textBox5.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term");
                return;
            }

            if (cmbSearchType.SelectedItem.ToString() == "Patients")
            {
                var patients = Patient.SearchPatients(searchTerm);
                dataGridView1.DataSource = patients;
            }
            else if(cmbSearchType.SelectedItem.ToString() == "Doctors")
            {
                var doctors = Doctor.SearchDoctors(searchTerm);
                dataGridView1.DataSource = doctors;
            }
            else if (cmbSearchType.SelectedItem.ToString() == "Appointments")
            {
                var appointments = Appointment.SearchAppointments(searchTerm);
                dataGridView1.DataSource = appointments;
            }
            else if (cmbSearchType.SelectedItem.ToString() == "Medical Records")
            {
                var medicalRecords = MedicalRecordForm.SearchMedicalRecords(searchTerm);
                dataGridView1.DataSource = medicalRecords;
            }
            else if (cmbSearchType.SelectedItem.ToString() == "Bills")
            {
                var bills = Bill.SearchBills(searchTerm);
                dataGridView1.DataSource = bills;
            }
            else
            {
                MessageBox.Show("Please select a valid search type");
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                string searchType = cmbSearchType.SelectedItem.ToString();

                if (searchType == "Patients")
                {
                    Patient patientForm = new Patient();
                    patientForm.Show();
                    this.Hide();
                    patientForm.LoadPatientData(row);
                }
                else if (searchType == "Doctors")
                {
                    Doctor doctorForm = new Doctor();
                    doctorForm.Show();
                    this.Hide();
                    doctorForm.LoadDoctorData(row);
                }
                else if (searchType == "Appointments")
                {
                    Appointment appointmentForm = new Appointment();
                    appointmentForm.Show();
                    this.Hide();
                    appointmentForm.LoadAppointmentData(row);
                }
                else if (searchType == "Medical Records")
                {
                    MedicalRecordForm medicalRecordForm = new MedicalRecordForm();
                    medicalRecordForm.Show();
                    this.Hide();
                    medicalRecordForm.LoadMedicalRecordData(row);
                }
                else if (searchType == "Bills")
                {
                    Bill billForm = new Bill();
                    billForm.Show();
                    this.Hide();
                    billForm.LoadBillData(row);
                }
            }
        }


    }
}
