namespace HospitalManagementSystem.Models
{
    public class MedicalRecord
    {
        public int RecordId { get; set; } // Assuming 'mid' is the primary key
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Treatment { get; set; }
        public DateTime RecordDate { get; set; }
        public string TestResults { get; set; }
        public string Notes { get; set; }
    }

}
