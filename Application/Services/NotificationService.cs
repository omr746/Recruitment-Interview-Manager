using Application.Interfaces;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Application.Services
{
    public class NotificationService:INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        public NotificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _unitOfWork.Notifications.GetAllAsync();
        }
        public async Task AddAsync(NotificationDto model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), "Notification model cannot be null");
            }
            var notification = new Notification
            {
               Message=model.Message,
               CreatedAt=model.CreatedAt,   
               UserId=model.UserId, 

            };
            await _unitOfWork.Notifications.AddAsync(notification);
          
        }
        public async Task UpdateAsync(int id, NotificationDto model)
        {
            var notification = await _unitOfWork.Notifications.GetByIdAsync(id);
            if (notification == null)
                throw new Exception($"Notifiction with id {id} not found");
             notification.Message = model.Message;    
            notification.CreatedAt = model.CreatedAt;
            notification.UserId = model.UserId;   
           
        }
        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Notifications.DeleteAsync(id);
           
        }
        public async Task<Notification> GetByIdAsync(int id)
        {
            var notification = await _unitOfWork.Notifications.GetByIdAsync(id);
            if (notification == null)
                throw new Exception($"notification with id {id} not found");
            return notification;
        }
       public async  Task<IEnumerable<Notification>> GetNotificationsbyUserId(string id)
        {
            var notifications=await _unitOfWork.Notifications.GetNotificationsbyUserId(id);
            if(notifications == null)
            {
                throw new Exception($"user id {id} not have notifications");
            }
            return notifications;
        }

    }
}
