using Domain.Dtos;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetAllAsync();
      
        Task<Notification> GetByIdAsync(int id);

        Task AddAsync(NotificationDto model);
        Task UpdateAsync(int id, NotificationDto model);
        Task DeleteAsync(int id);
        Task<IEnumerable<Notification>> GetNotificationsbyUserId(string id);
    }
}
