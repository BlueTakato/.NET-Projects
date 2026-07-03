using Microsoft.AspNetCore.SignalR;

namespace ProjectAgileStorm.Hubs
{
    public class PokerHub : Hub
    {
        public async Task JoinRoom(string roomCode)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomCode);
            await Clients.Group(roomCode).SendAsync("UserJoined", Context.ConnectionId);
        }
        public async Task LeaveRoom(string roomCode)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomCode);
            await Clients.Group(roomCode).SendAsync("UserLeft", Context.ConnectionId);
        }
        public async Task SendVote(string roomCode, int taskId, int voteValue)
        {
            await Clients.Group(roomCode).SendAsync("ReceiveVote", taskId, voteValue);
        }
    }
}
