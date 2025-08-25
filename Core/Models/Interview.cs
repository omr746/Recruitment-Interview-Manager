using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Domain.Models
{
    public class Interview
    {
        [Key]
        public int InterviewId { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public application Application { get; set; }  

        [Required]
        public DateTime ScheduledAt { get; set; }
        [Required]  
        public string Location { get; set; }    
        public string Notes { get; set; }
    }
}
