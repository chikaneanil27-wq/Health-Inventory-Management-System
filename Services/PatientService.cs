using HIMSWebAPI.Data;
using HIMSWebAPI.Interface;
using HIMSWebAPI.Models;

namespace HIMSWebAPI.Services
{
    public class PatientService : IPatientService
    {
        private readonly AppDbContext _db;
        public PatientService(AppDbContext db) { _db = db; }


        public async Task<Patient> RegisterAsync(Patient p)
        {
            _db.Patients.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }


        public async Task<Patient> GetAsync(int id) => await _db.Patients.FindAsync(id);
    }
}
