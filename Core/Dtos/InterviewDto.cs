using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class InterviewDto
    {
     
        [Required]
        public int ApplicationId { get; set; }
        [Required]
      
        public DateTime ScheduledAt { get; set; }
        [Required]
       
        public string Location { get; set; }
        public string Notes { get; set; }
    }
}
