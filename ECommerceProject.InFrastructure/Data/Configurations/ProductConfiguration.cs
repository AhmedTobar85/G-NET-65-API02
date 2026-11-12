using ECommerceProject.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
               .HasMaxLength(100);
            builder.Property(p => p.Description)
                .HasMaxLength(500);
            builder.Property(p => p.PictureUrl)
                .HasMaxLength(200);
            builder.Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.HasOne(p => p.ProductBrand)
                .WithMany(pb => pb.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.ProductType)
                .WithMany(pb => pb.Products)
                .HasForeignKey(p => p.TypeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(pt => pt.Name);
            builder.HasIndex(pt => pt.Price);
        }
    }
}
