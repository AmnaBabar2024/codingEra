using Application.DTOs;
using Microsoft.AspNetCore.SignalR;

namespace TicTacToe_API.Hubs
{
    public class GameHub : Hub
    {
        public async Task SendMove(GameStatusDTO gameStatus)
        {
            await Clients.All.SendAsync("ReceiveMove", gameStatus);
        }
        //public async Task JoinGame(string gameId)
        //{
        //    await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
        //}
    }
}
