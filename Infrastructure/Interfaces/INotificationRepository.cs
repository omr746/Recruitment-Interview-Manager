using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Interfaces
{
    public interface INotificationRepository:IBaseRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetNotificationsbyUserId(string userid);
    }
}
