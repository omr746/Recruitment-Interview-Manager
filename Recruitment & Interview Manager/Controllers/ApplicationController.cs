using Application.Interfaces;
using Application.Services;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Recruitment___Interview_Manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationController(IApplicationService applicationService,IUnitOfWork unitOfWork)
        {
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
        }
        [HttpPost("Add")]
        [Authorize(Policy = "UserPolicy")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddApplication([FromForm] ApplicationDto model)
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
                if (await _applicationService.CheckApply(model.JobId, model.ApplicantId)){
                    return BadRequest(new { message = "User has already applied for this job." });
                }

                if (model.ResumeFile != null && model.ResumeFile.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ResumeFile.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ResumeFile.CopyToAsync(stream);
                    }

                    // Save URL in the model
                    model.ResumeUrl = $"{Request.Scheme}://{Request.Host}/resumes/{fileName}";
                }
                await _applicationService.AddAsync(model);
                await _unitOfWork.SaveChangesAsync();


                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Application Added Successfully!",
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
        [Authorize(Policy = "UserPolicy")]
        public async Task<IActionResult> Update(int id, ApplicationDto model)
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

                if (model.ResumeFile != null && model.ResumeFile.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ResumeFile.FileName);
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ResumeFile.CopyToAsync(stream);
                    }

                    // Save URL in the model
                    model.ResumeUrl = $"{Request.Scheme}://{Request.Host}/resumes/{fileName}";
                }

                await _applicationService.UpdateAsync(id, model);
                await _unitOfWork.SaveChangesAsync();       
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Application Updated Successfully!",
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
        [HttpGet("GetById/{id}")]
        [Authorize(Roles = "User,HR")]

        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var application = await _applicationService.GetByIdAsync(id);
                if (application == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "application not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = application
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
        [Authorize(Roles = "User,HR")]

        public async Task<IActionResult> GetByuserId(string id)
        {
            try
            {
                var application = await _applicationService.GetApplicationsbyuserid(id);
                if (application == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "application not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = application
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
        [HttpGet("GetJobByUserId/{id}")]
        [Authorize(Roles = "User,HR")]

        public async Task<IActionResult> GetJobByUserId(string id)
        {
            try
            {
                var application = await _applicationService.GetJobsofuser(id);
                if (application == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "application not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = application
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
        [HttpGet("GetAll")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var applications = await _applicationService.GetAllAsync();
                if (applications == null || !applications.Any())
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "No application found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = applications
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
                var appliaction = await _applicationService.GetByIdAsync(id);
                if (appliaction == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "appliaction not found",
                    });
                }
                await _applicationService.DeleteAsync(id);

                await _unitOfWork.SaveChangesAsync();
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "application Deleted Successfully!",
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
        [HttpGet("GetApplicationsForHr/{id}")]
        [Authorize(Roles = "HR")]

        public async Task<IActionResult> GetApplicationsForHr(string id)
        {
            try
            {
                var application = await _applicationService.GetApplicationsForHr(id);
                if (application == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "application not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = application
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
