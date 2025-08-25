using Domain.Dtos;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IApplicationService
    {
        Task<IEnumerable<application>> GetAllAsync();
        Task<application> GetByIdAsync(int id);
        Task AddAsync(ApplicationDto model);
        Task UpdateAsync(int id, ApplicationDto model);
        Task DeleteAsync(int id);
        Task UpdateStatusAsync(int id ,ApplicationStatus status);
        Task<bool> CheckApply(int jobid, string applicantid);
        Task<IEnumerable<application>> GetApplicationsbyuserid(string applicantid);
        Task<ActionResult<IEnumerable<AppDto>>> GetJobsofuser(string Id);
       Task<ActionResult<IEnumerable<AppDto>>> GetApplicationsForHr(string Id);

    }
}
