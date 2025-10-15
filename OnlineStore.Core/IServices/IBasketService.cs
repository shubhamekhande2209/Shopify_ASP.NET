using OnlineStore.Core.DTOs.Basket;
using OnlineStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.IServices
{
    public interface IBasketService
    {
        Task<CustometBasketDTO> GetBasketByIdAsync(string id);
        Task<CustomerBasket> UpdateOrCreateBasketAsync(CustometBasketDTO custometBasketDTO);
        Task DeletingBasketAsync(string id);
    }
}
