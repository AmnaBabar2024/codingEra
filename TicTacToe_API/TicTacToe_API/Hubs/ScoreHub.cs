using Microsoft.AspNetCore.SignalR;

namespace TicTacToe_API.Hubs
{
    public class ScoreHub : Hub
    {
        public async Task SendScoreUpdate(string player)
        {
            await Clients.All.SendAsync("ScoreUpdated", player);
        }
    }
}
