using HIMSWebAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIMSWebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/emr")]
    public class EmrController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmrController(AppDbContext db) { _db = db; }


        [HttpGet("patient/{id}")]
        public async Task<IActionResult> GetPatientRecord(int id)
        {
            var patient = await _db.Patients.FindAsync(id);
            if (patient == null) return NotFound();


            // In a real app, include visits, notes, meds, labs etc. Here we return patient + appointments + simple audit
            var appts = await _db.Appointments.Where(a => a.PatientId == id).ToListAsync();
            return Ok(new { patient, appointments = appts });
        }
    }
}
