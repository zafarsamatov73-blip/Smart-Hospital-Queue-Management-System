using HospitalQueueManagement.Models;

namespace HospitalQueueManagement.Interfaces
{
    public interface IQueueService
    {
        void AddPatient(Patient patient);
        void RemovePatient(int id);
        void ShowPatients();
        void CallNextPatient();
    }
}