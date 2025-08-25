using Domain.Dtos;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthRepository
    {
        Task<User> RegisterAsync(RegisterDto model);
        Task<User> LoginAsync(LoginDto model);
       
        Task<bool> Logout();
        
        
        Task<bool> UserExists(string userName);
        bool StoreTokenAsync(User user, string token);
    }
}
