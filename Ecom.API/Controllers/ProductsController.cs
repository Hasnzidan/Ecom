using AutoMapper;
using Ecom.API.Helper;
using Ecom.core.DTO;
using Ecom.core.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseController
    {
        public ProductsController(IUnitOfWork work, IMapper mapper) : base(work, mapper) { }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await work.ProductRepository
                .GetAllAsync(x => x.Category, x => x.photos);

            var result = mapper.Map<List<ProductDTO>>(products);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await work.ProductRepository
                .GetByIdAsync(id, x => x.Category, x => x.photos);

            if (product is null)
                return NotFound(new ResponseAPI(StatusCodes.Status404NotFound, $"Product with Id = {id} was not found."));

            var result = mapper.Map<ProductDTO>(product);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] AddProductDTO productDTO)
        {
            await work.ProductRepository.AddAsync(productDTO);
            return StatusCode(StatusCodes.Status201Created, new ResponseAPI(StatusCodes.Status201Created, "Product has been added."));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductDTO updateProductDTO)
        {
            await work.ProductRepository.UpdateAsync(updateProductDTO);
            return Ok(new ResponseAPI(StatusCodes.Status200OK, "Product has been updated."));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await work.ProductRepository
                .GetByIdAsync(id, x => x.photos, c => c.Category);

            if (product is null)
                return NotFound(new ResponseAPI(StatusCodes.Status404NotFound, $"Product with Id = {id} was not found."));

            await work.ProductRepository.DeleteAsync(product);
            return Ok(new ResponseAPI(StatusCodes.Status200OK, "Product has been deleted."));
        }
    }
}
