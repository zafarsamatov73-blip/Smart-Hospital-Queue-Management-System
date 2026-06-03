namespace HospitalQueueManagement.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }

        public Person(int id, string fullName, int age)
        {
            Id = id;
            FullName = fullName;
            Age = age;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Ism: {FullName}");
            Console.WriteLine($"Yosh: {Age}");
        }
    }
}