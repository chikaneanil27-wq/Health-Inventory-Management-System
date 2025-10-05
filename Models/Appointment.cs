using System.ComponentModel.DataAnnotations;

namespace HIMSWebAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        [Required] 
        public int PatientId { get; set; }
        public string? Clinician { get; set; }
        [Required] 
        public DateTime Start { get; set; }
        [Required] 
        public DateTime End { get; set; }
        public string? Notes { get; set; }

        public Patient Patient { get; set; }
    }
}
