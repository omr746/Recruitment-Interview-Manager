using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Infrastructure.Interfaces;
using System.Threading.Tasks;
using Domain.Models;
using Domain.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class JobService:IJobService
    {
        private readonly IUnitOfWork _unitOfWork;
        public JobService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<Job>> GetAllAsync()
        {
            return await _unitOfWork.Jobs.GetAllAsync();
        }
        public async Task<IEnumerable<Job>> Getjobsbyhrid(string hrid)
        {
            return await _unitOfWork.Jobs.Getjobsbyhrid(hrid);
        }
        public async Task AddAsync(JobDto model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), "Job model cannot be null");
            }

            var job = new Job
            {
                Title = model.Title,    
                Description = model.Description,    
                HRId = model.HRId,  
                Location = model.Location,  
                CreatedAt = model.CreatedAt,    
                Deadline = model.Deadline,  
                CompanyName=model.Company
            
            };
            await _unitOfWork.Jobs.AddAsync(job);
        
        }
        public async Task UpdateAsync(int id,JobDto model)
        {
            var job = await _unitOfWork.Jobs.GetByIdAsync(id);
            if (job == null)
                throw new Exception($"job with id {id} not found");
           job.Location = model.Location;   
            job.Deadline = model.Deadline;  
            job.CreatedAt = model.CreatedAt;    
            job.Description = model.Description;   
            job.HRId = model.HRId;
            job.CompanyName = model.Company;
            job.Location = model.Location;
            job.Title = model.Title;
            
        }
        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Jobs.DeleteAsync(id);
            
        }
        public async Task<Job> GetByIdAsync(int id)
        {
            var jobs = await _unitOfWork.Jobs.GetByIdAsync(id);
            if (jobs == null)
                throw new Exception($"jobs with id {id} not found");
            return jobs;
        }
       public async Task<IEnumerable<Job>> GetActiveJobs()
        {
            return await _unitOfWork.Jobs.GetActiveJobs();
        }

    }
}
