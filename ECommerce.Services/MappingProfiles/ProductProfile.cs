using AutoMapper;
using ECommerce.Domin.Enities.ProductModule;
using ECommerce.Shared.DTOS.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDTO>();
            CreateMap<Product ,  ProductDTO>()
                .ForMember(dept => dept.ProductType, opt => opt.MapFrom(src => src.ProductTypes.Name))
                .ForMember(dept => dept.ProductType, opt => opt.MapFrom(src => src.ProductBrands.Name));
            CreateMap<ProductType, TypeDTO>();
        }
    }
}
