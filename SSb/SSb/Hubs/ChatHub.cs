using Microsoft.AspNetCore.SignalR;

namespace SSb.Hubs;

public class ChatHub : Hub
{
    // Send message to a specific user connection
    public async Task SendPrivateMessage(string connectionId, string fromUser, string message)
    {
        await Clients.Client(connectionId).SendAsync("ReceivePrivateMessage", fromUser, message);
    }

    // Broadcast to a room (group)
    public async Task SendMessageToRoom(string roomName, string fromUser, string message)
    {
        await Clients.Group(roomName).SendAsync("ReceiveRoomMessage", fromUser, message);
    }

    public async Task JoinRoom(string roomName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).SendAsync("UserJoined", Context.ConnectionId);
    }

    public async Task LeaveRoom(string roomName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).SendAsync("UserLeft", Context.ConnectionId);
    }

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    // Typing indicator
    public async Task Typing(string roomName, string fromUser)
    {
        await Clients.GroupExcept(roomName, Context.ConnectionId).SendAsync("UserTyping", fromUser);
    }
}
