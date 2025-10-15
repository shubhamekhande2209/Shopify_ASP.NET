using AutoMapper;
using OnlineStore.Core;
using OnlineStore.Core.DTOs.Products;
using OnlineStore.Core.Entities;
using OnlineStore.Core.Helper;
using OnlineStore.Core.IServices;
using OnlineStore.Core.Specifications;
using OnlineStore.Core.Specifications.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Service.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapperr;
        public ProductService(IUnitOfWork unitOfWork,IMapper mapperr)
        {
            _unitOfWork = unitOfWork;
            _mapperr = mapperr;
        }
        
        public async Task<PagenationResponse<ProductDTO>> GetAllProductsAsync(ProductSpecParam productSpecParam)
        {
            var specifications = new ProductSpecifications(productSpecParam);
            var products = await _unitOfWork.Repository<Product, int>().GetAllAsync(specifications);
            var mappedProducts = _mapperr.Map<IEnumerable<ProductDTO>>(products);
            var countspecifications = new ProductWithCountSpecifications(productSpecParam);
            var count =  await _unitOfWork.Repository<Product, int>().GetCountAsync(countspecifications);
          
            return new PagenationResponse<ProductDTO>(productSpecParam.PageSize, productSpecParam.PageIndex, count, mappedProducts);

        }

        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            var specifications = new ProductSpecifications(id);
            var product = await _unitOfWork.Repository<Product,int>().GetAsync(specifications);
            var mappedProduct=_mapperr.Map<ProductDTO>(product);
            return mappedProduct;
        }
        
        public async Task<IEnumerable<TypeBrandDTO>> GetAllBrandsAsync()
        {
            var specifications = new BaseSpecifications<ProductBrand, int>();

            var brands = await _unitOfWork.Repository<ProductBrand, int>().GetAllAsync(specifications);
            var mappedbrands=    _mapperr.Map<IEnumerable<TypeBrandDTO>>(brands);
            return mappedbrands;

        }

        public async Task<IEnumerable<TypeBrandDTO>> GetAllTypesAsync()
        {
            var specifications = new BaseSpecifications<ProductType, int>();
            var types = await _unitOfWork.Repository<ProductType, int>().GetAllAsync(specifications);
            var mappedtypes = _mapperr.Map<IEnumerable<TypeBrandDTO>>(types);
            return mappedtypes;
        }

    }
}
