using AutoMapper;
using Ecom.API.Helper;
using Ecom.core.DTO;
using Ecom.core.Entites.Product;
using Ecom.core.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : BaseController
    {
        public CategoriesController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await work.CategoryRepository.GetAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await work.CategoryRepository.GetByIdAsync(id);
            if (category is null)
                return NotFound(new ResponseAPI(StatusCodes.Status404NotFound, $"Category with Id = {id} was not found."));

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CategoryDTO categoryDTO)
        {
            var category = mapper.Map<Category>(categoryDTO);
            await work.CategoryRepository.AddAsync(category);
            return StatusCode(StatusCodes.Status201Created, new ResponseAPI(StatusCodes.Status201Created, "Category has been added."));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDTO categoryDTO)
        {
            var existing = await work.CategoryRepository.GetByIdAsync(id);
            if (existing is null)
                return NotFound(new ResponseAPI(StatusCodes.Status404NotFound, $"Category with Id = {id} was not found."));

            var category = mapper.Map<Category>(categoryDTO);
            await work.CategoryRepository.UpdateAsync(category);
            return Ok(new ResponseAPI(StatusCodes.Status200OK, "Category has been updated."));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var existing = await work.CategoryRepository.GetByIdAsync(id);
            if (existing is null)
                return NotFound(new ResponseAPI(StatusCodes.Status404NotFound, $"Category with Id = {id} was not found."));

            await work.CategoryRepository.DeleteAsync(id);
            return Ok(new ResponseAPI(StatusCodes.Status200OK, "Category has been deleted."));
        }
    }
}
