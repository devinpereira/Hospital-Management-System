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
using HospitalManagementSystem.Services;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static HospitalManagementSystem.Patient;
using static HospitalManagementSystem.Models.MedicalRecord;

namespace HospitalManagementSystem
{
    public partial class MedicalRecordForm : Form
    {
        private MedicalRecord currentRecord;

        public MedicalRecordForm()
        {
            InitializeComponent();
            LoadPatients();
            LoadDoctors();
            dateTimePicker1.Value = DateTime.Today;
            currentRecord = new MedicalRecord();
        }

        private void LoadPatients()
        {
            comboBox1.DataSource = Patient.GetAllPatients();
            comboBox1.DisplayMember = "PatientName";
            comboBox1.ValueMember = "PatientName";
        }

        private void LoadDoctors()
        {
            comboBox2.DataSource = Doctor.GetAllDoctors();
            comboBox2.DisplayMember = "DoctorName";
            comboBox2.ValueMember = "DoctorName";
        }

        private void LoadPatientRecords()
        {
            if (comboBox1.SelectedItem != null)
            {
                string patientName = comboBox1.SelectedItem.ToString();
                dataGridView1.DataSource = MedicalRecordService.GetPatientRecords(patientName);
            }
        }

        public void LoadMedicalRecordData(DataGridViewRow row)
        {
            currentRecord.RecordId = row.Cells["mid"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["mid"].Value) : 0;
            currentRecord.PatientName = row.Cells["patientname"].Value != DBNull.Value ? row.Cells["patientname"].Value.ToString() : string.Empty;
            currentRecord.DoctorName = row.Cells["doctorname"].Value != DBNull.Value ? row.Cells["doctorname"].Value.ToString() : string.Empty;
            currentRecord.Diagnosis = row.Cells["diagnosis"].Value != DBNull.Value ? row.Cells["diagnosis"].Value.ToString() : string.Empty;
            currentRecord.Prescription = row.Cells["prescription"].Value != DBNull.Value ? row.Cells["prescription"].Value.ToString() : string.Empty;
            currentRecord.Treatment = row.Cells["treatment"].Value != DBNull.Value ? row.Cells["treatment"].Value.ToString() : string.Empty;
            currentRecord.RecordDate = row.Cells["record_date"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["record_date"].Value) : DateTime.Today;
            currentRecord.TestResults = row.Cells["test_results"].Value != DBNull.Value ? row.Cells["test_results"].Value.ToString() : string.Empty;
            currentRecord.Notes = row.Cells["notes"].Value != DBNull.Value ? row.Cells["notes"].Value.ToString() : string.Empty;

            comboBox1.Text = currentRecord.PatientName;
            comboBox2.Text = currentRecord.DoctorName;
            dateTimePicker1.Value = currentRecord.RecordDate;
            txtDiagnosis.Text = currentRecord.Diagnosis;
            txtPrescription.Text = currentRecord.Prescription;
            txtTreatment.Text = currentRecord.Treatment;
            txtTestResults.Text = currentRecord.TestResults;
            txtNotes.Text = currentRecord.Notes;
        }
        private void dgvRecords_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];

                LoadMedicalRecordData(row);

                
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                currentRecord.PatientName = comboBox1.Text;
                currentRecord.DoctorName = comboBox2.Text;
                currentRecord.RecordDate = dateTimePicker1.Value;
                currentRecord.Diagnosis = txtDiagnosis.Text;
                currentRecord.Prescription = txtPrescription.Text;
                currentRecord.Treatment = txtTreatment.Text;
                currentRecord.TestResults = txtTestResults.Text;
                currentRecord.Notes = txtNotes.Text;

                MedicalRecordService.AddMedicalRecord(currentRecord);
                MedicalRecordData();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                currentRecord.PatientName = comboBox1.Text;
                currentRecord.DoctorName = comboBox2.Text;
                currentRecord.RecordDate = dateTimePicker1.Value;
                currentRecord.Diagnosis = txtDiagnosis.Text;
                currentRecord.Prescription = txtPrescription.Text;
                currentRecord.Treatment = txtTreatment.Text;
                currentRecord.TestResults = txtTestResults.Text;
                currentRecord.Notes = txtNotes.Text;

                MedicalRecordService.UpdateMedicalRecord(currentRecord);
                MedicalRecordData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentRecord.RecordId > 0)
            {
                MedicalRecordService.DeleteMedicalRecord(currentRecord.RecordId);
            }
            MedicalRecordData();
        }

        private void MedicalRecordForm_Load(object sender, EventArgs e)
        {
            MedicalRecordData();
        }
        private void MedicalRecordData()
        {
            string query = "select * from records";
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

        private void btnSearch_Click(object sender, EventArgs e)
        {

            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term");
                return;
            }


            var MedicalRecords = MedicalRecordForm.SearchMedicalRecords(searchTerm);
            dataGridView1.DataSource = MedicalRecords;

        }
        private DataTable ConvertToDataTable(List<MedicalRecord> records)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("mid", typeof(int));
            dt.Columns.Add("patientname", typeof(string));
            dt.Columns.Add("doctorname", typeof(string));
            dt.Columns.Add("diagnosis", typeof(string));
            dt.Columns.Add("prescription", typeof(string));
            dt.Columns.Add("treatment", typeof(string));
            dt.Columns.Add("record_date", typeof(DateTime));
            dt.Columns.Add("test_results", typeof(string));
            dt.Columns.Add("notes", typeof(string));

            foreach (var record in records)
            {
                dt.Rows.Add(record.RecordId, record.PatientName, record.DoctorName, record.Diagnosis, record.Prescription, record.Treatment, record.RecordDate, record.TestResults, record.Notes);
            }

            return dt;
        }

        public static DataTable SearchMedicalRecords(string searchTerm)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT * FROM records 
                     WHERE mid LIKE @search 
                     OR patientname LIKE @search
                     OR doctorname LIKE @search
                     OR diagnosis LIKE @search
                     OR prescription LIKE @search
                     OR treatment LIKE @search
                     OR record_date LIKE @search
                     OR test_results LIKE @search
                     OR notes LIKE @search";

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


        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadPatientRecords();
            MedicalRecordData();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            txtDiagnosis.Clear();
            txtPrescription.Clear();
            txtTreatment.Clear();
            txtTestResults.Clear();
            txtNotes.Clear();
        }


        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Please select a patient.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Please select a doctor.");
                return false;
            }

            if (dateTimePicker1.Value > DateTime.Today)
            {
                MessageBox.Show("Record date cannot be in the future.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text) || txtDiagnosis.Text.Length > 500)
            {
                MessageBox.Show("Please enter a valid diagnosis (max 500 characters).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrescription.Text) || txtPrescription.Text.Length > 500)
            {
                MessageBox.Show("Please enter a valid prescription (max 500 characters).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTreatment.Text) || txtTreatment.Text.Length > 500)
            {
                MessageBox.Show("Please enter a valid treatment (max 500 characters).");
                return false;
            }

            if (txtTestResults.Text.Length > 1000)
            {
                MessageBox.Show("Test results cannot exceed 1000 characters.");
                return false;
            }

            if (txtNotes.Text.Length > 1000)
            {
                MessageBox.Show("Notes cannot exceed 1000 characters.");
                return false;
            }

            return true;
        }

    
    }
}