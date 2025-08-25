using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class application
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public string ApplicantId { get; set; }

        [ForeignKey(nameof(ApplicantId))]
        public User Applicant { get; set; }  

        [Required]
        public int JobId { get; set; }

        [ForeignKey(nameof(JobId))]
        public Job Job { get; set; }  

        [MaxLength(255)]
        public string ResumeUrl { get; set; }

        [Required]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
    public enum ApplicationStatus
    {
        Submitted,
        InReview,
        InterviewScheduled,
        Rejected,
        Accepted
    }
}
