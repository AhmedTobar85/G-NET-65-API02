using AutoMapper;
using ECommerceProject.Application.DTOs.Products;
using ECommerceProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.Profiles
{
    internal class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
            CreateMap<Product, ProductDto>().
                ForMember(dst => dst.ProductType, opt => opt.MapFrom(src => src.ProductType.Name)).
                ForMember(dst => dst.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name)).
                ForMember(dst => dst.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());
        }
    }
}
