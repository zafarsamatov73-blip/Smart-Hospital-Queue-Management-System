namespace HospitalQueueManagement.Models
{
    public class EmergencyPatient : VipPatient
    {
        public string AmbulanceNumber { get; set; }

        public EmergencyPatient(
            int id,
            string fullName,
            int age,
            string disease,
            int queueNumber,
            string vipLevel,
            string ambulanceNumber)
            : base(id, fullName, age, disease,
                  queueNumber, vipLevel)
        {
            AmbulanceNumber = ambulanceNumber;
        }
    }
}