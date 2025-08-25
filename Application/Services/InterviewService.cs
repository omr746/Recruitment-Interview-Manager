using Application.Interfaces;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;


namespace Application.Services
{
    public class InterviewService:IInterviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InterviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<Interview>> GetAllAsync()
        {
            return await _unitOfWork.Interviews.GetAllAsync();
        }
        public async Task<IEnumerable<Interview>> GetInterviewsbydateAsync(DateTime date)
        {
            return await _unitOfWork.Interviews.GetInterviewbydate(date);
        }
        public async Task AddAsync(InterviewDto model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), "Interview model cannot be null");
            }
            var interview = new Interview
            {
               ApplicationId = model.ApplicationId, 
               ScheduledAt= model.ScheduledAt,  
               Notes = model.Notes, 
               Location = model.Location,   

            };
            await _unitOfWork.Interviews.AddAsync(interview);
            
        }
        public async Task UpdateAsync(int id, InterviewDto model)
        {
            var interview = await _unitOfWork.Interviews.GetByIdAsync(id);
            if (interview == null)
                throw new Exception($"interview with id {id} not found");
            interview.ApplicationId=model.ApplicationId;
            interview.ScheduledAt=model.ScheduledAt;    
            interview.Notes=model.Notes;  
            interview.Location=model.Location;  
           
        }
        public async Task DeleteAsync(int id)
        {
            await _unitOfWork.Interviews.DeleteAsync(id);
          
        }
        public async Task<Interview> GetByIdAsync(int id)
        {
            var interview = await _unitOfWork.Interviews.GetByIdAsync(id);
            if (interview == null)
                throw new Exception($"interview with id {id} not found");
            return interview;
        }

    }
}
