using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class AppDto
    {
        public int ApplicationId { get; set; }
        public string JobTitle { get; set; }      
        public string Description { get; set; }
        public string ApplicantEmail{ get; set; }
        public string ApplicantName { get; set; }
        public string CompanyName { get; set; }    
        public string Location { get; set; }        
        public string ResumeUrl { get; set; }
        public string Status { get; set; }          
        public DateTime AppliedAt { get; set; }
    }
}
