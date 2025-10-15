using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Errors;
using OnlineStore.Repository.Data.Contexts;

namespace OnlineStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuggyController : ControllerBase
    {
        private readonly StoreDbContext _storeDbContext;

        public BuggyController(StoreDbContext storeDbContext)
        {
            _storeDbContext = storeDbContext;
        }
      
        [HttpGet("NotFoundError")]
        public async Task<IActionResult> NotFoundResponse()
        {
            var brand = await _storeDbContext.Brands.FindAsync(100);
            if(brand == null) return NotFound(new APIErrorRespose(404));
            return Ok(brand);
        }
       
        [HttpGet("ServerError")]
        public async Task<IActionResult> ServerErrorResponse()
        {
            var brand = await _storeDbContext.Brands.FindAsync(100);
            var brandstring = brand.ToString();
            return Ok(brandstring);
        }
        
        [HttpGet("BadRequestErroronly")]
        public async Task<IActionResult> BadRequestResponse()
        {
            return BadRequest(new APIErrorRespose(400));
        }
       
        [HttpGet("BadRequestError/{id}")]
        public async Task<IActionResult> BadRequestResponsee(int id)
        {
            return Ok();
        }
        
        [HttpGet("UnAuthorizedone")]
        public async Task<IActionResult> UnAuthorizedResponse()
        {
            return Unauthorized(new APIErrorRespose(401));
        }

    }
}
