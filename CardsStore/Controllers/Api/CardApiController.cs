using CardsStore.Data;
using CardsStore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace CardsStore.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CardApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CardApiController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddCard(Card Add)
        {
            _context.Cards.Add(Add);
            _context.SaveChanges();
            return Ok(Add);
        }
        [HttpGet]
        public IActionResult GetAllCards()
        {
            var data = _context.Cards
            .Include(c => c.Category)
            .ToList();

            return Ok(data);
        
    }
        [HttpGet]
        public IActionResult GetCardbyId(int id)
        {
            var data = _context.Cards
          .Where(x => x.CategoryId == id)
          .ToList();
            return Ok(data);
        }
    }
}

