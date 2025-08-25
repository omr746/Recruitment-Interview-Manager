using Application.Interfaces;
using Application.Services;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Recruitment___Interview_Manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IApplicationService _applicationService;
        private readonly IJobService _jobService;

        public NotificationController(INotificationService notificationService , IUnitOfWork unitOfWork,IApplicationService applicationService,IJobService jobService)
        {
            _notificationService = notificationService;
            _unitOfWork = unitOfWork;
            _applicationService = applicationService;
            _jobService = jobService;
        }
        [HttpGet("GetAll")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var notificatons = await _notificationService.GetAllAsync();
                if (notificatons == null || !notificatons.Any())
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "No notification found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = notificatons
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
                var notification = await _notificationService.GetByIdAsync(id);
                if (notification== null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "notification not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = notification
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
        [HttpGet("GetByuserId/{id}")]
        [Authorize(Roles = "HR,User")]
        public async Task<IActionResult> GetByuserId(string id)
        {
            try
            {
                var notification = await _notificationService.GetNotificationsbyUserId(id);
               
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = notification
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
        [HttpPut("Reject")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> Reject(int appid)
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

                var application = await _applicationService.GetByIdAsync(appid);
                var job = await _jobService.GetByIdAsync(application.JobId);
                if (application == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Application with Id {appid} not found."
                    });
                }
                var notification = new NotificationDto
                {
                    Message = $"Sorry, your application for {job.Title} has been rejected.",
                    CreatedAt = DateTime.UtcNow,
                    UserId = application.ApplicantId
                };

                await _notificationService.AddAsync(notification);
                await _applicationService.UpdateStatusAsync(appid, ApplicationStatus.Rejected);
                await _unitOfWork.SaveChangesAsync();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Application rejected successfully",
                    Alert = "Notification Added Successfully!",
                    Data = new
                    {
                        ApplicationId = application.ApplicationId,
                        ApplicationStatus = ApplicationStatus.Rejected.ToString(),
                        NotificationMessage = notification.Message,
                        NotificationDate = notification.CreatedAt
                    }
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

        [HttpPost("Add")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> Add(NotificationDto model)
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
                if (model == null)
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Notification data can't be null",
                    });
                }
                await _notificationService.AddAsync(model);
                await _unitOfWork.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Job Added Successfully!",
                    Data = model
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = ex.Message,
                });
            }
        }
        [HttpPut("Update")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> Update(int id, NotificationDto model)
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

                await _notificationService.UpdateAsync(id, model);
                await _unitOfWork.SaveChangesAsync();

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Job Updated Successfully!",
                    Data = model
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
        [HttpDelete("Delete")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var notification = await _notificationService.GetByIdAsync(id);
                if (notification == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "notification not found",
                    });
                }
                await _notificationService.DeleteAsync(id);

                await _unitOfWork.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Notification Deleted Successfully!",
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
