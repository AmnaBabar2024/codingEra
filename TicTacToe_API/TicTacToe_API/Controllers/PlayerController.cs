using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TicTacToe_API.Filters;

namespace TicTacToe_API.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    //[ApiKey]
    public class PlayerController : ControllerBase
    {
        private readonly TicTacToeContext _context;

        public PlayerController(TicTacToeContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Player>>> GetScores()
        {
            var scores = await _context.Players.ToListAsync();
            return Ok(scores);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateScore([FromBody] string winner)
        {
            if (string.IsNullOrWhiteSpace(winner))
                return BadRequest("Winner name must be provided.");

            var player = await _context.Players.FirstOrDefaultAsync(p => p.Name == winner);
            if (player == null)
            {
                player = new Player
                {
                    Name = winner,
                    Wins = 1,
                    Losses = 0,
                    Draws = 0
                };
                _context.Players.Add(player);
            }
            else
            {
                player.Wins++;
                _context.Players.Update(player);
            }

            await _context.SaveChangesAsync();
            return Ok(player);
        }

       
        [HttpPost("draw")]
        public async Task<IActionResult> UpdateDraw()
        {
            var draw = await _context.Players.FirstOrDefaultAsync(p => p.Name == "Draw");
            if (draw == null)
            {
                draw = new Player
                {
                    Name = "Draw",
                    Wins = 0,
                    Losses = 0,
                    Draws = 1
                };
                _context.Players.Add(draw);
            }
            else
            {
                draw.Draws++;
                _context.Players.Update(draw);
            }

            await _context.SaveChangesAsync();
            return Ok(draw);
        }

     
        [HttpPost("history")]
        public async Task<IActionResult> SaveGameHistory([FromBody] string winner)
        {
            if (string.IsNullOrWhiteSpace(winner))
                return BadRequest("Winner name must be provided.");

            var history = new GameHistory
            {
                Winner = winner,
                PlayedAt = DateTime.UtcNow
            };

            _context.GameHistory.Add(history);
            await _context.SaveChangesAsync();

            return Ok(history);
        }

        [HttpDelete]
        public async Task<IActionResult> ResetScores()
        {
            _context.Players.RemoveRange(_context.Players);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
