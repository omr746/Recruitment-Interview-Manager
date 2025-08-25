using Domain.Dtos;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Interfaces
{
    public interface IApplicationRepository:IBaseRepository<application>
    {
        Task<bool> CheckApply(int jobid,string applicantid);
        Task<IEnumerable<application>> GetApplicationsbyuserid(string applicantid);
        Task<ActionResult<IEnumerable<AppDto>>> GetByJob(string Id);
        Task<ActionResult<IEnumerable<AppDto>>> GetApplicationsForHr(string Id);
    }
}
