using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeCostCalculator.Models;

namespace RecipeCostCalculator.Controllers
    {
    public class IngredientsController : Controller
        {
        private readonly RecipeDbContext _context;

        public IngredientsController(RecipeDbContext context)
            {
            _context = context;
            }

        // GET: Ingredients
        public async Task<IActionResult> Index()
            {
            var ingredients = await _context.Ingredients
                .Include(i => i.Unit)
                .Include(i => i.Currency)
                .ToListAsync();

            return View(ingredients);
            }
        }
    }