using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Errors;

namespace OnlineStore.API.Controllers
{
    [Route("error/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : ControllerBase
    {

        public IActionResult Error (int code)
        {
            return NotFound(new APIErrorRespose(StatusCodes.Status404NotFound,"Not Found EndPoint"));
        }
    } 
}
