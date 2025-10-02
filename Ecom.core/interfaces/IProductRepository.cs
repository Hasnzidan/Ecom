using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecom.core.DTO;
using Ecom.core.Entites.Product;

namespace Ecom.core.interfaces
{
   public interface IProductRepository:IGenericRepositry<Product>
    {
        Task<bool> AddAsync(AddProductDTO productDTO);
        Task<bool> UpdateAsync(UpdateProductDTO updateproductDTO);
        Task DeleteAsync(Product product);
    }
}
