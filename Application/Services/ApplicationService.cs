using Application.Interfaces;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Application.Services
{
    public class ApplicationService:IApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationService(IUnitOfWork unitOfWork)

        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<application>> GetAllAsync()
        {
            return await _unitOfWork.Applications.GetAllAsync();
        }
       public async Task<bool> CheckApply(int jobid, string applicantid)
        {
            return await _unitOfWork.Applications.CheckApply(jobid, applicantid);  
        }
        public async Task AddAsync(ApplicationDto model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), "Applicaton model cannot be null");
            }

            var application = new application
            {
                ApplicantId= model.ApplicantId, 
                JobId= model.JobId, 
                ResumeUrl= model.ResumeUrl, 
            };
            await _unitOfWork.Applications.AddAsync(application);
            
        }
        public async Task UpdateAsync(int id, ApplicationDto model)
        {
            var application = await _unitOfWork.Applications.GetByIdAsync(id);
            if (application == null)
                throw new Exception($"Application with id {id} not found");
           application.JobId= model.JobId;
            application.ApplicantId= model.ApplicantId;
             application.ResumeUrl= model.ResumeUrl;
           
        }
        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Applications.DeleteAsync(id);
           
        }
        public async Task<application> GetByIdAsync(int id)
        {
            var application = await _unitOfWork.Applications.GetByIdAsync(id);
            if (application == null)
                throw new Exception($"application with id {id} not found");
            return application;
        }

        public async Task UpdateStatusAsync(int id, ApplicationStatus status)
        {
            var application = await _unitOfWork.Applications.GetByIdAsync(id);
            if (application == null)
                throw new Exception($"application with id {id} not found");
            application.Status=status;
           

        }
       public async Task<IEnumerable<application>> GetApplicationsbyuserid(string applicantid)
        {
            return await _unitOfWork.Applications.GetApplicationsbyuserid(applicantid);
        }
       public async  Task<ActionResult<IEnumerable<AppDto>>> GetJobsofuser(string Id)
        {
            return await _unitOfWork.Applications.GetByJob(Id);
        }
        public async Task<ActionResult<IEnumerable<AppDto>>> GetApplicationsForHr(string Id)
        {
            return await _unitOfWork.Applications.GetApplicationsForHr(Id); 
        }

    }
}
