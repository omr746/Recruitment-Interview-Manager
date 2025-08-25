using Azure.Core.Serialization;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Implements
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context  =context;
            Jobs= new JobRepository(context);
            Applications=new ApplicationRepository(context);
            Interviews=new InterviewRepository(context);    
            Notifications=new NotificationRepository(context);
        }
        public IJobRepository Jobs { get; set; }
        public  IApplicationRepository Applications { get; set; }
        public  IInterviewRepository Interviews { get; set;}
        public INotificationRepository Notifications { get; set; }  
        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    }
}
