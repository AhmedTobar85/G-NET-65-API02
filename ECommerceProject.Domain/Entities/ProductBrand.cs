using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Domain.Entities
{
    public class ProductBrand : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = [];
    }
}
