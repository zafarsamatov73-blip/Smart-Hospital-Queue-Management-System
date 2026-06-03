namespace HospitalQueueManagement.Models
{
    public class VipPatient : Patient
    {
        public string VipLevel { get; set; }

        public VipPatient(int id, string fullName, int age,
            string disease, int queueNumber,
            string vipLevel)
            : base(id, fullName, age, disease, queueNumber)
        {
            VipLevel = vipLevel;
        }

        public sealed override void ShowInfo()
        {
            Console.WriteLine("=== VIP BEMOR ===");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Ism: {FullName}");
            Console.WriteLine($"Yosh: {Age}");
            Console.WriteLine($"Kasallik: {Disease}");
            Console.WriteLine($"Navbat: {QueueNumber}");
            Console.WriteLine($"VIP: {VipLevel}");
        }
    }
}