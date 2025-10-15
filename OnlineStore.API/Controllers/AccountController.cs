using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Errors;
using OnlineStore.Core.DTOs.Authentications;
using OnlineStore.Core.IServices;

namespace OnlineStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
            var user = await _userService.LoginAsync(loginDTO);
            if (user == null) return Unauthorized(new APIErrorRespose(StatusCodes.Status401Unauthorized,"Invalid Login.. !"));
            return Ok(user);
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
        {
            var user = await _userService.RegisterAsync(registerDTO);
            if (user == null) return BadRequest(new APIErrorRespose(StatusCodes.Status400BadRequest, "Invalid Register.. !"));
            return Ok(user);
        }
    }
}
