using ClassicCocktails.Application.DTOs;
using ClassicCocktails.Application.UseCases.Cocktails;
using ClassicCocktails.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ClassicCocktails.Api.Controllers
{
    [ApiController]
    [Route("api/cocktails")]
    public class CocktailController : ControllerBase
    {
        private readonly GetAllCocktailsUseCase _getAllCocktails;
        private readonly GetCocktailByIdUseCase _getById;

        public CocktailController(GetAllCocktailsUseCase getAllCocktails, GetCocktailByIdUseCase getById) 
        {
            _getAllCocktails = getAllCocktails;
            _getById = getById;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CocktailSummaryDto>>> GetAll(CancellationToken cancellationToken) 
        {
            var cocktails = await _getAllCocktails.ExecuteAsync(cancellationToken);

            return Ok(cocktails);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cocktail>> GetById(int id, CancellationToken cancellationToken) 
        {
            var cocktail = await _getById.ExecuteAsync(id, cancellationToken);

            if (cocktail == null) 
            {
                return NotFound();
            }

            return cocktail;
        }
    }
}
