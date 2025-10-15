using OnlineStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.Specifications.Products
{
    public class ProductSpecifications : BaseSpecifications<Product,int>
    {
        public ProductSpecifications(int id):base(p=>p.Id==id)
        {
            ApplyIncludes();
        }
        public ProductSpecifications(ProductSpecParam productSpecParam):base(p=>
        (!productSpecParam.BrandId.HasValue|| productSpecParam.BrandId == p.BrandId) && 
        (!productSpecParam.TypeId.HasValue || productSpecParam.TypeId == p.TypeId) && 
        (string.IsNullOrEmpty(productSpecParam.Search)||p.Name.Contains(productSpecParam.Search)))
        {
            if (!string.IsNullOrEmpty(productSpecParam.Sort))
            {
                switch (productSpecParam.Sort) 
                {
                    case "priceAsc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "priceDsc":
                        AddOrderByDescending( p => p.Price);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
            else
            {
                AddOrderBy(p => p.Name);
            }
            ApplyIncludes();
            ApplyPagenation(productSpecParam.PageSize * (productSpecParam.PageIndex- 1), productSpecParam.PageSize);
        }
        private void ApplyIncludes()
        {
            Includes.Add(p => p.Brand);
            Includes.Add(p => p.Type);
        }
    }
}
