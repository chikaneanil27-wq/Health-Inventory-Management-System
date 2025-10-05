using HIMSWebAPI.Interface;
using HIMSWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace HIMSWebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/appointments")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _svc;
        public AppointmentsController(IAppointmentService svc) { _svc = svc; }


        [HttpPost]
        public async Task<IActionResult> Schedule([FromBody] Appointment appt)
        {
            try
            {
                var created = await _svc.ScheduleAsync(appt);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(); // For brevity, implement as needed
    }
}
