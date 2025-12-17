using AutoMapper;
using ECommerce.Domin.Contracts;
using ECommerce.Domin.Enities.ProductModule;
using ECommerce.ServiceAbstraction;
using ECommerce.Services.Exceptions;
using ECommerce.Services.Specification;
using ECommerce.Shared;
using ECommerce.Shared.DTOS.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork=unitOfWork;
            _mapper=mapper;
        }
        public async Task<IEnumerable<BrandDTO>> GetAllBrendsAsync()
        {
            var Brands = await _unitOfWork.GetRepository<ProductBrand , int>().GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDTO>>(Brands);
        }

        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var Spac = new ProductWithBrandAndTypeSpecification(queryParams);
            var Products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(Spac);
            var DataToReturn = _mapper.Map<IEnumerable<ProductDTO>>(Products);
            // countOfPageSize
            var CountOfReturnedData = DataToReturn.Count();
            var CountSpec = new ProductCountSpecification(queryParams);
            var CountOfProducts = await _unitOfWork.GetRepository<Product, int>().CountAsync(CountSpec);
            return new PaginatedResult<ProductDTO>(queryParams.PageIndex, CountOfReturnedData, CountOfProducts, DataToReturn);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var Types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(Types);
        }

        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            var Spac = new ProductWithBrandAndTypeSpecification(id);
            var Product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Spac);
            if (Product is null)
                throw new ProductNotFoundException(id);
            return _mapper.Map<ProductDTO>(Product);
        }
    }
}
