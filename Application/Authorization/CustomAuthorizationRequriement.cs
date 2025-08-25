using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Authorization
{
    public class CustomAuthorizationRequriement : IAuthorizationRequirement
    {
        public List<string> AllowedRoles { get; }
        public CustomAuthorizationRequriement(List<string> allowedRoles)
        {
            AllowedRoles = allowedRoles ?? new List<string>();
        }
    }
}
