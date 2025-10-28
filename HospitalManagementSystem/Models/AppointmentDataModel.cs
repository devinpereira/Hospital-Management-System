namespace HospitalManagementSystem.Models
{
    public class AppointmentDataModel
    {
        public int AppointmentID { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateTime RecordDate { get; set; }
        public string Status { get; set; }
    }
}
