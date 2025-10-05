using HIMSWebAPI.Models;

namespace HIMSWebAPI.Interface
{
    public interface IPatientService
    {
        Task<Patient> RegisterAsync(Patient p);
        Task<Patient> GetAsync(int id);
    }
}
