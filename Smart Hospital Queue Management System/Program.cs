using HospitalQueueManagement.Models;
using HospitalQueueManagement.Services;76h

QueueService queue = new QueueService();

Doctor doctor =
    new Doctor(1, "Dr. Xasanov", "Terapevt");

int id = 1;
int queueNumber = 1;

while (true)
{
    Console.Clear();

    Console.WriteLine("====================================");
    Console.WriteLine("SMART HOSPITAL MANAGEMENT SYSTEM");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Oddiy bemor qo'shish");
    Console.WriteLine("2. VIP bemor qo'shish");
    Console.WriteLine("3. Tez yordam bemorini qo'shish");
    Console.WriteLine("4. Barcha bemorlarni ko'rish");
    Console.WriteLine("5. Keyingi bemorni chaqirish");
    Console.WriteLine("6. Bemorni o'chirish");
    Console.WriteLine("7. Shifokor ma'lumotlari");
    Console.WriteLine("8. Polimorfizm testi");
    Console.WriteLine("0. Chiqish");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            {
                Console.Write("Ism: ");
                string name = Console.ReadLine();

                Console.Write("Yosh: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Kasallik: ");
                string disease = Console.ReadLine();

                Patient patient =
                    new Patient(id++, name, age,
                        disease, queueNumber++);

                queue.AddPatient(patient);

                Console.WriteLine("Qo'shildi.");
                break;
            }

        case "2":
            {
                Console.Write("Ism: ");
                string name = Console.ReadLine();

                Console.Write("Yosh: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Kasallik: ");
                string disease = Console.ReadLine();

                Console.Write("VIP Daraja: ");
                string vip = Console.ReadLine();

                VipPatient patient =
                    new VipPatient(
                        id++, name, age,
                        disease,
                        queueNumber++,
                        vip);

                queue.AddPatient(patient);

                Console.WriteLine("VIP bemor qo'shildi.");
                break;
            }

        case "3":
            {
                Console.Write("Ism: ");
                string name = Console.ReadLine();

                Console.Write("Yosh: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Kasallik: ");
                string disease = Console.ReadLine();

                Console.Write("Mashina raqami: ");
                string amb = Console.ReadLine();

                EmergencyPatient patient =
                    new EmergencyPatient(
                        id++, name, age,
                        disease,
                        queueNumber++,
                        "Emergency",
                        amb);

                queue.AddPatient(patient, true);

                Console.WriteLine("Tez yordam bemori qo'shildi.");
                break;
            }

        case "4":
            queue.ShowPatients();
            break;

        case "5":
            queue.CallNextPatient();
            break;

        case "6":
            Console.Write("ID: ");
            int removeId =
                int.Parse(Console.ReadLine());

            queue.RemovePatient(removeId);
            break;

        case "7":
            Console.WriteLine($"ID: {doctor.Id}");
            Console.WriteLine($"Ism: {doctor.FullName}");
            Console.WriteLine($"Mutaxassislik: {doctor.Speciality}");
            break;

        case "8":
            {
                Person[] people =
                {
                new Patient(1,"Ali",25,"Gripp",1),
                new VipPatient(2,"Aziza",30,"Yurak",2,"Gold"),
                new EmergencyPatient(3,"Sardor",40,"Jarohat",3,"Platinum","01A123BC")
            };

                foreach (var person in people)
                {
                    person.ShowInfo();
                    Console.WriteLine();
                }

                break;
            }

        case "0":
            return;
    }

    Console.WriteLine();
    Console.WriteLine("Davom etish uchun Enter...");
    Console.ReadLine();
}