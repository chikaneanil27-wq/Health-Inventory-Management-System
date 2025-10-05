using HIMSWebAPI.Models;

namespace HIMSWebAPI.Interface
{
    public interface IAppointmentService
    {
        Task<Appointment> ScheduleAsync(Appointment appt);
        Task<bool> HasConflictAsync(string clinician, DateTime start, DateTime end, int? excludeId = null);
    }
}
