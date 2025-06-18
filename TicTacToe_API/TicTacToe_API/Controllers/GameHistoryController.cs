using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static TicTacToe_API.Controllers.PlayerController;

namespace TicTacToe_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class GameHistoryController : ControllerBase
    {
        private readonly TicTacToeContext _context;

        public GameHistoryController(TicTacToeContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GameHistory>>> GetHistory()
        {
            var history = await _context.GameHistory
                .OrderByDescending(h => h.PlayedAt)
                .ToListAsync();

            return Ok(history);
        }
    }
}