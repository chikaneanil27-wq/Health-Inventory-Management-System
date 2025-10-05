using HIMSWebAPI.Data;
using HIMSWebAPI.Interface;
using HIMSWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HIMSWebAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _db;
        public AppointmentService(AppDbContext db) { _db = db; }


        public async Task<Appointment> ScheduleAsync(Appointment appt)
        {
            if (await HasConflictAsync(appt.Clinician, appt.Start, appt.End))
                throw new InvalidOperationException("Appointment conflicts with existing booking.");


            _db.Appointments.Add(appt);
            await _db.SaveChangesAsync();
            return appt;
        }


        public async Task<bool> HasConflictAsync(string clinician, DateTime start, DateTime end, int? excludeId = null)
        {
            return await _db.Appointments
            .AnyAsync(a => a.Clinician == clinician
            && a.Id != (excludeId ?? 0)
            && a.Start < end
            && a.End > start);
        }
    }
}
