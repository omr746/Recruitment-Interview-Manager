using Application.Interfaces;
using Domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Recruitment___Interview_Manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase

    {
        private readonly IAuthRepository _authRepository;
        private readonly ITokenService _tokenService;
        public AuthController(IAuthRepository authRepository, ITokenService tokenService)
        {
            _authRepository = authRepository;
            _tokenService = tokenService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid) {
                var user = await _authRepository.RegisterAsync(model);
                if (user == null)
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,

                        Message = "User already exists",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                }
                else
                {
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "User registered successfully",
                        Data = user
                    });
                }
            }
            else
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "ModelStateError",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (ModelState.IsValid) {
                var user = await _authRepository.LoginAsync(model);
                if(user == null)
                {
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status401Unauthorized,
                        Message = "Invalid username or password",
                    });
                }
                else
                {
                    string token = await _tokenService.GenerateJwtToken(user);
                    
                    string role = await _tokenService.GetRole(user);
                    _authRepository.StoreTokenAsync(user, token);

                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "User logged in successfully",
                        Data = new
                        {
                            UserId = user.Id,
                            UserName = user.UserName,
                            Email = user.Email,
                            token = token,
                            role=role
                            
                        }

                    });

                }


            }
            else
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "ModelStateError",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

        }
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            await _authRepository.Logout();
            return Ok("Logout Succefully");

        }
    }
}
