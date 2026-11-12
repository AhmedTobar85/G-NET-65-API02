using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Application.DTOs.Products
{
    public class ProductDto
    {
        //Id, Name, Description, PictureUrl, Price, ProductBrand, ProductTyp
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; } 
        public string ProductBrand { get; set; } = default!;
        public string ProductType { get; set; } = default!;
    }
}
