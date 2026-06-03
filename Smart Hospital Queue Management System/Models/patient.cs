namespace HospitalQueueManagement.Models
{
    public class Patient : Person
    {
        public string Disease { get; set; }
        public int QueueNumber { get; set; }

        public Patient(int id, string fullName, int age,
            string disease, int queueNumber)
            : base(id, fullName, age)
        {
            Disease = disease;
            QueueNumber = queueNumber;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Ism: {FullName}");
            Console.WriteLine($"Yosh: {Age}");
            Console.WriteLine($"Kasallik: {Disease}");
            Console.WriteLine($"Navbat: {QueueNumber}");
        }
    }
}