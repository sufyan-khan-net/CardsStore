using CardsStore.Data;
using CardsStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CardsStore.Controllers.Api
{
    [Route("api/[controller]")]
    
    public class CategoryApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoryApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddCategory([FromBody] Category Add)
        {
            if (Add == null)
                return BadRequest("Invalid data");

            _context.Categories.Add(Add);
            _context.SaveChanges();

            return Ok(Add);
        }
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = _context.Categories.ToList();
            return Ok(categories);

        }
    }
}
