using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Application.Authorization
{
    public class CustomAuthorizationHandler : AuthorizationHandler<CustomAuthorizationRequriement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
            CustomAuthorizationRequriement requirement)
        {
            var roleClaim = context.User.FindFirst(r => r.Type == ClaimTypes.Role);
            if(roleClaim is not null && requirement.AllowedRoles.Contains(roleClaim.Value))
            {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }

    }
}
