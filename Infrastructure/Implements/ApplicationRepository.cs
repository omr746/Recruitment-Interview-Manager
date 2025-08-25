using Domain.Dtos;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Implements
{
    public class ApplicationRepository:BaseRepository<application>,IApplicationRepository   
    {
        private readonly AppDbContext _context;

        public ApplicationRepository(AppDbContext context):base(context)
        {
            _context = context;
        }
        public async Task<bool> CheckApply(int jobid, string applicantid)
        {
            var app= await _context.applications.FirstOrDefaultAsync(application => application.JobId==jobid&&application.ApplicantId==applicantid);
            if (app == null)
            {
                return false;   
            }
            else
            {
                return true;
            }
        }
       public async Task<IEnumerable<application>> GetApplicationsbyuserid(string applicantid)
        {
            return await _context.applications.Where(a=>a.ApplicantId == applicantid).ToListAsync();    
        }
        public async Task<ActionResult<IEnumerable<AppDto>>> GetByJob(string Id)
        {
            var applications = await _context.applications
                .Include(a => a.Applicant)
                .Include(a => a.Job)
                .Where(a => a.ApplicantId == Id)
                .Select(a => new AppDto
                {
                    ApplicationId = a.ApplicationId,
                    JobTitle = a.Job.Title,
                    CompanyName = a.Job.CompanyName,
                    ApplicantName = a.Applicant.UserName,
                    ApplicantEmail = a.Applicant.Email,
                    Location = a.Job.Location,
                    ResumeUrl = a.ResumeUrl,
                    Status = a.Status.ToString(),          
                    AppliedAt = a.AppliedAt
                })
                .ToListAsync();

            return applications;
        }
        public async Task<ActionResult<IEnumerable<AppDto>>> GetApplicationsForHr(string Id)
        {
            var applications = await _context.applications
                .Include(a => a.Applicant)
                .Include(a => a.Job)
                .Where(a => a.Job.HRId == Id)
                .Select(a => new AppDto
                {
                    ApplicationId = a.ApplicationId,
                    JobTitle = a.Job.Title,
                    ApplicantName = a.Applicant.UserName,
                    ApplicantEmail = a.Applicant.Email,
                    CompanyName = a.Job.CompanyName,
                    Location = a.Job.Location,
                    ResumeUrl = a.ResumeUrl,
                    Status = a.Status.ToString(),
                    AppliedAt = a.AppliedAt
                })
                .ToListAsync();

            return applications;
        }

    }
}
