using OnlineStore.Core;
using OnlineStore.Core.Entities;
using OnlineStore.Core.Entities.OrderEntity;
using OnlineStore.Core.IServices;
using OnlineStore.Core.Specifications.DelivaryMethods;
using OnlineStore.Core.Specifications.Orders;
using OnlineStore.Core.Specifications.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Service.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBasketService _basketService;
        public OrderService(IUnitOfWork unitOfWork,IBasketService basketService)
        {
            _unitOfWork = unitOfWork;
            _basketService = basketService;
        }
        
        public async Task<Order> CreateOrderAsync(string buyerEmail, string basketId, int delivaryMethodId, Address shippingAddress)
        {
            var basket = await _basketService.GetBasketByIdAsync(basketId);
            if (basket is null) return null;
            var orderItems = new List<OrderItem>();
            if (basket.BasketItems.Count() > 0)
            {
                foreach(var item in basket.BasketItems)
                {
                    var specifications = new ProductSpecifications(item.Id);
                    var product = await _unitOfWork.Repository<Product, int>().GetAsync(specifications);
                    var productOrderItem = new ProductItemOrder(product.Id,product.Name,product.PictureUrl);
                    var orderItem = new OrderItem(productOrderItem, product.Price,item.Quantatiy);
                    orderItems.Add(orderItem);
                }

            }

            var specification = new DelivaryMethodSpecifications(delivaryMethodId);
            var delivaryMethod = await _unitOfWork.Repository<DelivaryMethod, int>().GetAsync(specification);

            var subTotal = orderItems.Sum(p=>p.Price*p.Quantity);

            var order = new Order(buyerEmail,shippingAddress, delivaryMethod, orderItems, subTotal,"");

            await _unitOfWork.Repository<Order, int>().AddAsync(order);
            int result = await _unitOfWork.CompleteAsync();
            if (result <= 0) return null;
            else return order;

        }

        public async Task<Order?> GetOrderByIdForSpecificUserAsync(string buyerEmail, int orderId)
        {
            var specification = new OrderSpecifications(buyerEmail,orderId);
            var order = await _unitOfWork.Repository<Order,int>().GetAsync(specification);
            if(order is null) return null;
            return order;
        }

        public async Task<IEnumerable<Order>?> GetOrdersForSpecificUserAsync(string buyerEmail)
        {
            var specification = new OrderSpecifications(buyerEmail);
            var orders = await _unitOfWork.Repository<Order, int>().GetAllAsync(specification);
            if (orders is null) return null;
            return orders;
        }

        public async Task<IEnumerable<DelivaryMethod>?> GetAllDelivaryMethodsAsync()
        {
            var spec = new DelivaryMethodSpecifications();
            var delivaryMethods = await _unitOfWork.Repository<DelivaryMethod, int>().GetAllAsync(spec);
            if (delivaryMethods is null) return null;
            return delivaryMethods;
        }

    }
}
