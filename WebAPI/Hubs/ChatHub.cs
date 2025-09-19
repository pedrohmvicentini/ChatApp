using Application.Application.Services.Chat.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace WebAPI.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        private static readonly ConcurrentDictionary<string, ConcurrentBag<string>> _presence = new();

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public override async Task OnConnectedAsync()
        {
            var name = Context.User?.Identity?.Name ?? "Anonymous" + new Random().Next(1000);

            var bag = _presence.GetOrAdd(name, _ => new ConcurrentBag<string>());
            bag.Add(Context.ConnectionId);

            await _chatService.EnsureUserAsync(name);

            await Clients.All.SendAsync("UserConnected", name);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            foreach (var kv in _presence)
            {
                var bag = kv.Value;
                if (bag.Contains(Context.ConnectionId))
                {
                    var newBag = new ConcurrentBag<string>(bag.Where(id => id != Context.ConnectionId));
                    _presence[kv.Key] = newBag;
                    if (newBag.IsEmpty)
                    {
                        _presence.TryRemove(kv.Key, out _);
                        await Clients.All.SendAsync("UserDisconnected", kv.Key);
                    }
                    break;
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string text)
        {
            var senderName = Context.User?.Identity?.Name ?? "Unknown";
            var message = await _chatService.SendMessageAsync(senderName, text);
            await Clients.All.SendAsync("ReceiveMessage", message);
        }

        public Task<string[]> GetOnlineUsers()
        {
            var users = _presence.Keys.ToArray();
            return Task.FromResult(users);
        }
    }
}
