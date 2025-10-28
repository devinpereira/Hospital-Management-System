using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public static class MedicalRecordService
    {
        public static List<MedicalRecord> GetPatientRecords(string patientName)
        {
            var records = new List<MedicalRecord>();
            string query = "SELECT * FROM records WHERE patientname = @PatientName";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PatientName", patientName);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new MedicalRecord
                        {
                            RecordId = reader.GetInt32("mid"),
                            PatientName = reader.GetString("patientname"),
                            DoctorName = reader.GetString("doctorname"),
                            Diagnosis = reader.GetString("diagnosis"),
                            Prescription = reader.GetString("prescription"),
                            Treatment = reader.GetString("treatment"),
                            RecordDate = reader.GetDateTime("record_date"),
                            TestResults = reader.GetString("test_results"),
                            Notes = reader.GetString("notes")
                        });
                    }
                }
            }
            return records;
        }

        public static void AddMedicalRecord(MedicalRecord record)
        {
            string query = "INSERT INTO records (patientname, doctorname, diagnosis, prescription, treatment, record_date, test_results, notes) VALUES (@PatientName, @DoctorName, @Diagnosis, @Prescription, @Treatment, @RecordDate, @TestResults, @Notes)";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PatientName", record.PatientName);
                cmd.Parameters.AddWithValue("@DoctorName", record.DoctorName);
                cmd.Parameters.AddWithValue("@Diagnosis", record.Diagnosis);
                cmd.Parameters.AddWithValue("@Prescription", record.Prescription);
                cmd.Parameters.AddWithValue("@Treatment", record.Treatment);
                cmd.Parameters.AddWithValue("@RecordDate", record.RecordDate);
                cmd.Parameters.AddWithValue("@TestResults", record.TestResults);
                cmd.Parameters.AddWithValue("@Notes", record.Notes);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateMedicalRecord(MedicalRecord record)
        {
            string query = "UPDATE records SET patientname = @PatientName, doctorname = @DoctorName, diagnosis = @Diagnosis, prescription = @Prescription, treatment = @Treatment, record_date = @RecordDate, test_results = @TestResults, notes = @Notes WHERE mid = @RecordId";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RecordId", record.RecordId);
                cmd.Parameters.AddWithValue("@PatientName", record.PatientName);
                cmd.Parameters.AddWithValue("@DoctorName", record.DoctorName);
                cmd.Parameters.AddWithValue("@Diagnosis", record.Diagnosis);
                cmd.Parameters.AddWithValue("@Prescription", record.Prescription);
                cmd.Parameters.AddWithValue("@Treatment", record.Treatment);
                cmd.Parameters.AddWithValue("@RecordDate", record.RecordDate);
                cmd.Parameters.AddWithValue("@TestResults", record.TestResults);
                cmd.Parameters.AddWithValue("@Notes", record.Notes);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteMedicalRecord(int recordId)
        {
            string query = "DELETE FROM records WHERE mid = @RecordId";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RecordId", recordId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}