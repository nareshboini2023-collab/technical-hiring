using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gWorks.Hiring.Services.Models
{
    // Custom DTO for student schedule
    public class StudentScheduleDTO
    {
        public int StudentId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public List<ScheduleItem> Schedule { get; set; } = new List<ScheduleItem>();
        
    }
}
