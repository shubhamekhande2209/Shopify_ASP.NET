using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Attributes;
using OnlineStore.Core.DTOs.Products;
using OnlineStore.Core.Entities;
using OnlineStore.Core.Helper;
using OnlineStore.Core.IServices;
using OnlineStore.Core.Specifications.Products;

namespace OnlineStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        
        [HttpGet]

        public async Task<IActionResult> GetAllProducs([FromQuery]ProductSpecParam productSpecParam)
        {
            var products = await _productService.GetAllProductsAsync(productSpecParam);
            return Ok(products);
        }
       
        [HttpGet("brands")]
        [Authorize]
        public async Task<IActionResult> GetAllBrands()
        {
            var brands = await _productService.GetAllBrandsAsync();
            return Ok(brands);
        }
        
        [HttpGet("types")]
        public async Task<IActionResult> GetAllTypes()
        {
            var types = await _productService.GetAllTypesAsync();
            return Ok(types);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProdutByIdFromDb(int? id)
        {
            if(id == null) BadRequest("Invalid Id");
            var product = await _productService.GetProductByIdAsync(id.Value);
            if (product == null)return NotFound();
            return Ok(product);
        }

    }
}
