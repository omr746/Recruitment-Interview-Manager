using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Implements
{
    public class NotificationRepository: BaseRepository<Notification>,INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context):base(context)
        {
           _context=context;
        
        }
       public async  Task<IEnumerable<Notification>> GetNotificationsbyUserId(string userid)
        {
            return await _context.notifications.Where(notification => notification.UserId == userid)
                .ToListAsync();
        }

    }
}
