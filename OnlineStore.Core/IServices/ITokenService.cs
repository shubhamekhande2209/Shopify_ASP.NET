using Microsoft.AspNetCore.Identity;
using OnlineStore.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.IServices
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(ApplicationUser user,UserManager<ApplicationUser> userManager);
    }
}
