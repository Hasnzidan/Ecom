using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecom.core.Entites.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.infrastructure.Data.Confiq
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Description).IsRequired();
            builder.Property(p => p.NewPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.HasData(
              new Product
              {
                  Id = 1,
                  Name = "Product 1",
                  Description = "Description for Product 1",
                  NewPrice = 9.99m,
                  CategoryId = 1
              }
              );

        }
    }
}
