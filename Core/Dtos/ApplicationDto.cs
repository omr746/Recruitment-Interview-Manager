using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace Domain.Dtos
{
    public class ApplicationDto
    {

      
        [Required]
        public string ApplicantId { get; set; }

        [Required]
        public int JobId { get; set; }

      

        [MaxLength(255)]
        public string? ResumeUrl { get; set; }
      

        [Required]
       
        [JsonIgnore] // Prevent issues if you're accepting JSON
        public IFormFile? ResumeFile { get; set; }

    }
}
