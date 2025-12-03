using AutoMapper;
using ECommerce.Domin.Entities.ProductModule;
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
            CreateMap<Product, ProductDTO>()
                  .ForMember(dest => dest.ProductType, opt => opt.MapFrom(scr => scr.ProductTypes.Name))
                     .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(scr => scr.ProductBrands.Name));
            CreateMap<ProductType ,TypeDTO>();
        }
    }
}


