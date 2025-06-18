using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using TicTacToe_API.Hubs;
using Application.DTOs;

namespace TicTacToeShowdown_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private static readonly ConcurrentDictionary<Guid, string[,]> Games = new();
        private readonly IHubContext<GameHub> _hubContext;

        public GameController(IHubContext<GameHub> hubContext)
        {
            _hubContext = hubContext;
        }

        private List<List<string?>> ConvertBoardToList(string[,] board)
        {
            var result = new List<List<string?>>();
            for (int i = 0; i < 3; i++)
            {
                var row = new List<string?>();
                for (int j = 0; j < 3; j++)
                {
                    row.Add(board[i, j]);
                }
                result.Add(row);
            }
            return result;
        }

        [HttpPost("make-move")]
        public async Task<IActionResult> MakeMove([FromBody] MoveDTO move)
        {
            if (!Games.ContainsKey(move.GameId))
            {
                Games[move.GameId] = new string[3, 3];
            }

            var board = Games[move.GameId];

            if (move.Row < 0 || move.Row > 2 || move.Col < 0 || move.Col > 2)
                return BadRequest("Invalid position.");

            if (!string.IsNullOrEmpty(board[move.Row, move.Col]))
                return BadRequest("Cell already taken.");

            board[move.Row, move.Col] = move.Player;
            var winner = CheckWinner(board);
            bool isDraw = IsDraw(board);

            string nextTurn = move.Player == "X" ? "O" : "X";

            var result = new GameStatusDTO
            {
                Board = ConvertBoardToList(board),
                Winner = winner,
                CurrentTurn = winner != null || isDraw ? move.Player : nextTurn,
                IsDraw = isDraw
            };

            // Broadcast to all clients
            await _hubContext.Clients.All.SendAsync("ReceiveMove", result);

            return Ok(result);
        }

        private string? CheckWinner(string[,] board)
        {
            string? CheckLine(string a, string b, string c)
            {
                return (!string.IsNullOrEmpty(a) && a == b && b == c) ? a : null;
            }

            for (int i = 0; i < 3; i++)
            {
                if (CheckLine(board[i, 0], board[i, 1], board[i, 2]) is string rowWinner)
                    return rowWinner;
                if (CheckLine(board[0, i], board[1, i], board[2, i]) is string colWinner)
                    return colWinner;
            }

            if (CheckLine(board[0, 0], board[1, 1], board[2, 2]) is string diag1)
                return diag1;
            if (CheckLine(board[0, 2], board[1, 1], board[2, 0]) is string diag2)
                return diag2;

            return null;
        }

        private bool IsDraw(string[,] board)
        {
            foreach (var cell in board)
                if (string.IsNullOrEmpty(cell))
                    return false;
            return CheckWinner(board) == null;
        }
    }
}
