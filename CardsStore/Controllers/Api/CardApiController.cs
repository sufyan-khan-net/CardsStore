using CardsStore.Data;
using CardsStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace CardsStore.Controllers.Api
{
    [Route("api/[controller]")]
    
    public class CardApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CardApiController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddCard([FromBody]Card Add)
        {
            _context.Cards.Add(Add);
            _context.SaveChanges();
            return Ok(Add);
        }
        [HttpGet]
        public IActionResult GetCards()
        {
            var cards = _context.Cards
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.ShortDescription,
                    c.Price,
                    c.ImageUrl,
                    c.RarityBadge,
                    c.IsHot,
                    c.IsFavorite,
                    Category = new
                    {
                        c.Category.Id,
                        c.Category.Name
                    }
                })
                .ToList();

            return Ok(cards);
        }
        [HttpGet("{id}")]
        
        public IActionResult GetByCategory(int categoryId)
        {
            var cards = _context.Cards
                .Where(c => c.CategoryId == categoryId)
                .Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.ShortDescription,
                    c.Price,
                    c.ImageUrl,
                    c.RarityBadge,
                    c.IsHot,
                    c.IsFavorite,
                    Category = new
                    {
                        c.Category.Id,
                        c.Category.Name
                    }
                })
                .ToList();

            return Ok(cards);
        }
    }
}

