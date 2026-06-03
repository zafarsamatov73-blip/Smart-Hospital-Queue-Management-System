namespace HospitalQueueManagement.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Speciality { get; set; }

        public Doctor(int id, string fullName,
            string speciality)
        {
            Id = id;
            FullName = fullName;
            Speciality = speciality;
        }

        public void CallPatient(string patientName)
        {
            Console.WriteLine();
            Console.WriteLine($"Shifokor: {FullName}");
            Console.WriteLine($"Qabulga chaqirilmoqda: {patientName}");
        }
    }
}