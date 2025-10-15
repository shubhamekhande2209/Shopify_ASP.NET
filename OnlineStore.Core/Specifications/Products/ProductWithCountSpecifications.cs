using OnlineStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.Specifications.Products
{
    public class ProductWithCountSpecifications:BaseSpecifications<Product,int>
    {
        public ProductWithCountSpecifications(ProductSpecParam productSpecParam) : base(p => 
        (string.IsNullOrEmpty(productSpecParam.Search) || p.Name.Contains(productSpecParam.Search) &&
        (!productSpecParam.BrandId.HasValue || productSpecParam.BrandId == p.BrandId) && 
        (!productSpecParam.TypeId.HasValue || productSpecParam.TypeId == p.TypeId)))
        {
           
        }

    }
}
