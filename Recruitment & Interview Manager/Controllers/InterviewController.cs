using Application.Interfaces;
using Application.Services;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Recruitment___Interview_Manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewService _interviewService;
        private readonly INotificationService _notificationService;
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJobService _jobService;

        public InterviewController(IInterviewService interviewService,INotificationService notificationService, IApplicationService applicationService,IUnitOfWork unitOfWork, IJobService jobService)  
        {
            _interviewService = interviewService;
            _notificationService = notificationService;
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
            _jobService = jobService;
        }
        [HttpPost("Add")]
        [Authorize(Policy ="HRPolicy")]
        public async Task<IActionResult>Add([FromBody]InterviewDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "ModelStateError",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });
                }
                var application = await _applicationService.GetByIdAsync(model.ApplicationId);

                if (model == null)
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Interview data can't be null",
                    });
                }
                await _interviewService.AddAsync(model);
                var job = await _jobService.GetByIdAsync(application.JobId);
                var notification = new NotificationDto
                {
                    Message = $"Interview for job '{job.Title}' scheduled on {model.ScheduledAt:yyyy-MM-dd} at {model.ScheduledAt:HH:mm} in {model.Location}",

                    CreatedAt = DateTime.Now,
                    UserId=application.ApplicantId
                     
                };
                await _notificationService.AddAsync(notification);

                await _applicationService.UpdateStatusAsync(model.ApplicationId, ApplicationStatus.InterviewScheduled);
                await _unitOfWork.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Interview Added Successfully!",
                    Data = model
                });

            }
            catch (Exception ex) {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = ex.Message,
                });
            }

        }
       

        [HttpGet("GetAll")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var interviews = await _interviewService.GetAllAsync();
                if (interviews == null || !interviews.Any())
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "No Interviews found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = interviews
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = ex.Message,
                });
            }
        }
        [HttpGet("GetById/{id}")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var interview = await _interviewService.GetByIdAsync(id);
                if (interview == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "interview not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = interview
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = ex.Message,
                });
            }
        }


    }
}
