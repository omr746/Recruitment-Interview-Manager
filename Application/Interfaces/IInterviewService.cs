using Domain.Dtos;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IInterviewService
    {
        Task<IEnumerable<Interview>> GetAllAsync();
        Task<Interview> GetByIdAsync(int id);
        Task AddAsync(InterviewDto model);
        Task UpdateAsync(int id, InterviewDto model);
        Task DeleteAsync(int id);
        Task<IEnumerable<Interview>> GetInterviewsbydateAsync(DateTime date); 


    }
}
