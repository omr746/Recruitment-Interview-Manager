using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Implements
{
    public class JobRepository :BaseRepository<Job>,IJobRepository 
    {
        private readonly AppDbContext _context;

        public JobRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Job>> GetActiveJobs()
        {
            return await _context.jobs.Where(job => job.Deadline >= DateTime.UtcNow)
                     .ToListAsync();

        }
        public async Task<IEnumerable<Job>> Getjobsbyhrid(string hrid)
        {
            return await _context.jobs.Where(job => job.HRId == hrid)
                                .ToListAsync();
        }
    }
}
