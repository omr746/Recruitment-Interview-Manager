using Domain.Dtos;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IJobService
    {
        Task<IEnumerable<Job>>GetAllAsync();
        Task<IEnumerable<Job>> GetActiveJobs();
        Task<Job> GetByIdAsync(int id);
        Task<IEnumerable<Job>> Getjobsbyhrid(string hrid);

        Task AddAsync(JobDto model);
        Task UpdateAsync(int id,JobDto model);
        Task DeleteAsync(int id);

    }

}
