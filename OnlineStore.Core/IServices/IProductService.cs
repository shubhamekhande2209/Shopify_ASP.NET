using OnlineStore.Core.DTOs.Products;
using OnlineStore.Core.Entities;
using OnlineStore.Core.Helper;
using OnlineStore.Core.Specifications.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.IServices
{
    public interface IProductService
    {
        Task<PagenationResponse<ProductDTO>> GetAllProductsAsync(ProductSpecParam productSpecParam);
        Task<IEnumerable<TypeBrandDTO>> GetAllTypesAsync();
        Task<IEnumerable<TypeBrandDTO>> GetAllBrandsAsync();
        Task<ProductDTO> GetProductByIdAsync(int id);

    }
}

