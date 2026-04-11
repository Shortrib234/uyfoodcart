using Microsoft.AspNetCore.Mvc;

namespace UyFoodCart.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoodController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetFoods()
        {
            var foods = new List<string>
            {
                "Burger",
                "Pizza",
                "Biryani"
            };

            return Ok(foods);
        }
    }
}