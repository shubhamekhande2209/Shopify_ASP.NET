using OnlineStore.Core.DTOs.Authentications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.IServices
{
    public interface IUserService
    {
       Task<UserDTO> LoginAsync(LoginDTO loginDTO);
       Task<UserDTO> RegisterAsync(RegisterDTO registerDTO);
       Task<bool> CheckEmailExistAsync(string email);
    }
}
