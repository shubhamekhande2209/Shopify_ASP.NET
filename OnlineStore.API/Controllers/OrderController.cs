using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Errors;
using OnlineStore.Core.DTOs.Orders;
using OnlineStore.Core.Entities.OrderEntity;
using OnlineStore.Core.IServices;
using StackExchange.Redis;
using System.Security.Claims;

namespace OnlineStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService orderService,IMapper mapper) 
        {
            _orderService = orderService;
            _mapper = mapper;
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderDTO orderDTO)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (userEmail is null ) return Unauthorized(new APIErrorRespose(StatusCodes.Status401Unauthorized));
            var address = _mapper.Map<Address>(orderDTO.ShipToAddress);
            var order = _orderService.CreateOrderAsync(userEmail, orderDTO.BasketId,orderDTO.DelivaryMethodId, address);
            if (order is null) return BadRequest(new APIErrorRespose(StatusCodes.Status400BadRequest));
            return Ok(_mapper.Map<OrderToReturnDTO>(order));
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetOrderForSpecificUser(OrderDTO orderDTO)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (userEmail is null ) return Unauthorized(new APIErrorRespose(StatusCodes.Status401Unauthorized));
            var order = _orderService.GetOrdersForSpecificUserAsync(userEmail);
            if (order is null) return BadRequest(new APIErrorRespose(StatusCodes.Status400BadRequest));
            else return Ok(_mapper.Map<IEnumerable< OrderToReturnDTO>>(order));
        }
        [Authorize]
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(int orderId)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (userEmail is null) return Unauthorized(new APIErrorRespose(StatusCodes.Status401Unauthorized));
            var order = _orderService.GetOrderByIdForSpecificUserAsync(userEmail,orderId);
            if (order is null) return NotFound(new APIErrorRespose(StatusCodes.Status404NotFound));
            else return Ok(_mapper.Map<OrderToReturnDTO>(order));
        }
        [HttpGet("Delivary Methods")]
        public async Task<IActionResult> GetDelivaryMethods()
        {
            var delivaryMethods= await _orderService.GetAllDelivaryMethodsAsync();
            if (delivaryMethods is null) return BadRequest(new APIErrorRespose(StatusCodes.Status400BadRequest));
            return Ok(delivaryMethods);
        }

    }
}
