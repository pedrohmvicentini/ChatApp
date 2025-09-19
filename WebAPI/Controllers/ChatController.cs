using Application.Application.Services.Chat.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        public ChatController(IChatService chatService) => _chatService = chatService;

        [HttpGet("history")]
        public async Task<IActionResult> History([FromQuery] int take = 50)
        {
            var messages = await _chatService.GetLastMessagesAsync(take);
            return Ok(messages);
        }
    }
}
