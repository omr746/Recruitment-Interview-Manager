using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Interfaces
{
    public interface IUnitOfWork:IDisposable
    {

        IJobRepository Jobs { get; } 
        IApplicationRepository Applications { get;}
        IInterviewRepository Interviews { get;}
        INotificationRepository Notifications { get;}   
        Task<int> SaveChangesAsync();
    }
}
