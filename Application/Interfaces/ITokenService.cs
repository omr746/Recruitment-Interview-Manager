using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ITokenService
    {
        Task<String> GenerateJwtToken(User user);
        Task<String> GetRole(User user);
        bool StoreTokenAsync(User user, string token);
         
    }
}
