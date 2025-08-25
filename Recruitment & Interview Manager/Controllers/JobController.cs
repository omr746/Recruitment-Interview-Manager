using Application.Interfaces;
using Domain.Dtos;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Recruitment___Interview_Manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IUnitOfWork _unitOfWork;

        public JobController(IJobService jobService,IUnitOfWork unitOfWork)
        {
            _jobService = jobService;
            _unitOfWork = unitOfWork;
        }
        [HttpGet("GetAll")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var jobs = await _jobService.GetAllAsync();
                if (jobs == null || !jobs.Any())
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "No job found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = jobs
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
        [HttpGet("GetActiveJobs")]
        public async Task<IActionResult> GetActiveJobs()
        {
            try
            {
                var jobs = await _jobService.GetActiveJobs();
                if (jobs == null || !jobs.Any())
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "No Active job found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = jobs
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
                var job = await _jobService.GetByIdAsync(id);
                if (job == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "job not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = job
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
        [HttpGet("GetByHrId/{id}")]
        [Authorize(Policy = "HRPolicy")]
        public async Task<IActionResult> GetByHrId(string id)
        {
            try
            {
                var job = await _jobService.Getjobsbyhrid(id);
                if (job == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "job not found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    Data = job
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
        public async Task<IActionResult> Add(JobDto model)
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
                        Message = "Job data can't be null",
                    });
                }
                var hrId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (hrId == null)
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Hrid can't be null",
                    });
                }   
                model.HRId = hrId;
                await _jobService.AddAsync(model);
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
        public async Task<IActionResult> Update(int id, JobDto model)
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

                await _jobService.UpdateAsync(id, model);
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
        [Authorize(Policy ="HRPolicy")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var job = await _jobService.GetByIdAsync(id);
                if (job == null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Job not found",
                    });
                }
                await _jobService.DeleteAsync(id);
                
                await _unitOfWork.SaveChangesAsync();   
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "",
                    alert = "Job Deleted Successfully!",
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
