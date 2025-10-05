using HIMSWebAPI.Interface;
using HIMSWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace HIMSWebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/patients")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _svc;
        public PatientsController(IPatientService svc) { _svc = svc; }


        [HttpPost]
        public async Task<IActionResult> Register([FromBody] Patient payload)
        {
            var created = await _svc.RegisterAsync(payload);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _svc.GetAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }
    }
}
