using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        [Required]
        public string HRId { get; set; }  

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        [MaxLength(100)]
        public string Location { get; set; }
        public string CompanyName { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime Deadline{ get; set; }
        [ForeignKey(nameof(HRId))]
        public User HR { get; set; }

    }
}
