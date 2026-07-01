using FoodOrderAPI.Data;
using FoodOrderAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly FoodDbContext _context;
        private readonly ILogger<FoodController> _logger;

        public FoodController(FoodDbContext context, ILogger<FoodController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Food
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Food>>> GetFoods()
        {
            try
            {
                _logger.LogInformation("Fetching all food items.");

                var foods = await _context.Foods.ToListAsync();

                _logger.LogInformation("Successfully fetched {Count} food items.", foods.Count);

                return foods;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching food items.");

                return StatusCode(500, "An internal server error occurred.");
            }
        }

        // GET: api/Food/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Food>> GetFood(int id)
        {
            try
            {
                _logger.LogInformation("Fetching food item with ID {Id}.", id);

                var food = await _context.Foods.FindAsync(id);

                if (food == null)
                {
                    _logger.LogWarning("Food item with ID {Id} was not found.", id);
                    return NotFound("Food item not found.");
                }

                _logger.LogInformation("Food item with ID {Id} retrieved successfully.", id);

                return food;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching food item with ID {Id}.", id);

                return StatusCode(500, "An internal server error occurred.");
            }
        }

        // POST: api/Food
        [HttpPost]
        public async Task<ActionResult<Food>> AddFood(Food food)
        {
            try
            {
                _logger.LogInformation("Adding new food item: {FoodName}", food.Name);

                _context.Foods.Add(food);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Food item added successfully with ID {Id}.", food.Id);

                return CreatedAtAction(nameof(GetFood), new { id = food.Id }, food);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding food item.");

                return StatusCode(500, "An internal server error occurred.");
            }
        }

        // PUT: api/Food/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFood(int id, Food food)
        {
            try
            {
                _logger.LogInformation("Updating food item with ID {Id}.", id);

                if (id != food.Id)
                {
                    _logger.LogWarning("Food ID mismatch. URL ID: {UrlId}, Body ID: {BodyId}", id, food.Id);

                    return BadRequest("Food ID mismatch.");
                }

                var existingFood = await _context.Foods.FindAsync(id);

                if (existingFood == null)
                {
                    _logger.LogWarning("Food item with ID {Id} not found for update.", id);

                    return NotFound("Food item not found.");
                }

                existingFood.Name = food.Name;
                existingFood.Price = food.Price;
                existingFood.Category = food.Category;
                existingFood.IsAvailable = food.IsAvailable;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Food item with ID {Id} updated successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating food item with ID {Id}.", id);

                return StatusCode(500, "An internal server error occurred.");
            }
        }

        // DELETE: api/Food/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            try
            {
                _logger.LogInformation("Deleting food item with ID {Id}.", id);

                var food = await _context.Foods.FindAsync(id);

                if (food == null)
                {
                    _logger.LogWarning("Food item with ID {Id} not found for deletion.", id);

                    return NotFound("Food item not found.");
                }

                _context.Foods.Remove(food);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Food item with ID {Id} deleted successfully.", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting food item with ID {Id}.", id);

                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}