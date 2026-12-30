using ClassicCocktails.Application.DTOs.Categories;
using ClassicCocktails.Application.UseCases.Categories;
using Microsoft.AspNetCore.Mvc;

namespace ClassicCocktails.Api.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly GetAllCategoriesUseCase _getAllCategories;

        public CategoryController(GetAllCategoriesUseCase getAllCategoriesUseCase) 
        {
            _getAllCategories = getAllCategoriesUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken) 
        {
            var categories = await _getAllCategories.ExecuteAsync(cancellationToken);

            return Ok(categories);
        }
    }
}
