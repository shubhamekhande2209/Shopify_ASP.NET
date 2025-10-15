using AutoMapper;
using Microsoft.Extensions.Configuration;
using OnlineStore.Core.DTOs.Products;
using OnlineStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.Mapping.Products
{
    public class ProductProfile :Profile
    {
        public ProductProfile(IConfiguration configuration)
        {
            CreateMap<Product,ProductDTO>().ForMember(p=>p.BrandName,options=>options.MapFrom(p=>p.Brand.Name))
                                           .ForMember(p => p.TypeName, options => options.MapFrom(p => p.Type.Name))
                                           .ForMember(p=>p.PictureUrl, options => options.MapFrom(p => $"{configuration["BaseUrl"]}{p.PictureUrl}"));
            CreateMap<ProductBrand,TypeBrandDTO>();
            CreateMap<ProductType, TypeBrandDTO>();
        }
    }
}
