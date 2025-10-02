using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Ecom.core.DTO;
using Ecom.core.Entites.Product;
using Ecom.core.interfaces;
using Ecom.core.Services;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.infrastructure.Repositries
{
    class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly AppDbContext context;
        private readonly IMapper mapper;
        private readonly IImageManagementService imageManagementService;
        public ProductRepository(AppDbContext context, IMapper mapper, IImageManagementService imageManagementService) : base(context)
        {
            this.context = context;
            this.mapper = mapper;
            this.imageManagementService = imageManagementService;
        }

        public async Task<bool> AddAsync(AddProductDTO productDTO)
        {
            if (productDTO == null) return false;
            var product = mapper.Map<Product>(productDTO);
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            var ImagePath = await imageManagementService.AddImageAsync(productDTO.Photo, productDTO.Name);
            var photo = ImagePath.Select(Path => new Photo
            {
                ImageName = Path,
                ProductId = product.Id,
            }).ToList();
            await context.Photos.AddRangeAsync(photo);
            await context.SaveChangesAsync();
            return true;


        }

        public async Task<bool> UpdateAsync(UpdateProductDTO updateproductDTO)
        {
            if (updateproductDTO == null) return false;

            var FindProduct = await context.Products
                .Include(p => p.photos)
                .Include(c => c.Category)
                .FirstOrDefaultAsync(u=>u.Id == updateproductDTO.Id);

            if (FindProduct == null) return false;

            mapper.Map(updateproductDTO, FindProduct);

            var FindPhotos = await context.Photos.Where(p => p.ProductId == updateproductDTO.Id).ToListAsync();
            foreach (var photo in FindPhotos)
            {
                imageManagementService.DeleteImageAsync(photo.ImageName);
            }
            context.Photos.RemoveRange(FindPhotos);

            var ImagePath = await imageManagementService.AddImageAsync(updateproductDTO.Photo, updateproductDTO.Name);
            var photos = ImagePath.Select(Path => new Photo
            {
                ImageName = Path,
                ProductId = updateproductDTO.Id,
            }).ToList();
            await context.Photos.AddRangeAsync(photos);
            await context.SaveChangesAsync();
            return true;
        }
        public async Task DeleteAsync(Product product)
        {
            var FindPhotos = await context.Photos.Where(p => p.ProductId == product.Id).ToListAsync();
            foreach (var photo in FindPhotos)
            {
                imageManagementService.DeleteImageAsync(photo.ImageName);
            }
            context.Products.RemoveRange(product);
            await context.SaveChangesAsync();

        }

    }
}
