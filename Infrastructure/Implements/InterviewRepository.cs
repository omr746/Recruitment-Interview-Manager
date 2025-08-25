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
    public class InterviewRepository:BaseRepository<Interview>,IInterviewRepository  
    {
        private readonly AppDbContext _context;

        public InterviewRepository(AppDbContext context):base(context) 
        {
            _context = context;
        }
        public async Task<IEnumerable <Interview>> GetInterviewbydate(DateTime date)
        {
            return await _context.interviews.Where(interview => interview.ScheduledAt.Date == date).ToListAsync();
        }
    }
}
