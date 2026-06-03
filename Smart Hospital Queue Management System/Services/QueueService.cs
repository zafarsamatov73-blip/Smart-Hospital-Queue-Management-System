using HospitalQueueManagement.Interfaces;
using HospitalQueueManagement.Models;

namespace HospitalQueueManagement.Services
{
    public class QueueService : IQueueService
    {
        private Patient[] patients = new Patient[100];
        private int count = 0;

        public void AddPatient(Patient patient)
        {
            patients[count++] = patient;
        }

        public void AddPatient(Patient patient, bool isEmergency)
        {
            if (isEmergency)
            {
                for (int i = count; i > 0; i--)
                {
                    patients[i] = patients[i - 1];
                }

                patients[0] = patient;
                count++;
            }
            else
            {
                AddPatient(patient);
            }
        }

        public void RemovePatient(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (patients[i].Id == id)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        patients[j] = patients[j + 1];
                    }

                    count--;
                    Console.WriteLine("Bemor o'chirildi.");
                    return;
                }
            }

            Console.WriteLine("Bemor topilmadi.");
        }

        public void ShowPatients()
        {
            if (count == 0)
            {
                Console.WriteLine("Bemorlar mavjud emas.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                patients[i].ShowInfo();
                Console.WriteLine("-------------------");
            }
        }

        public void CallNextPatient()
        {
            if (count == 0)
            {
                Console.WriteLine("Navbat bo'sh.");
                return;
            }

            Console.WriteLine("Qabulga chaqirilmoqda:");
            patients[0].ShowInfo();

            for (int i = 0; i < count - 1; i++)
            {
                patients[i] = patients[i + 1];
            }

            count--;
        }
    }
}