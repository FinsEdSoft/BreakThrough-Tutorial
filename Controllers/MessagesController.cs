using BreakThroughAPI.Models;
using BreakThroughAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BreakThroughAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Route: api/messages/user/{userId}
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<UserMessage>>> GetMessagesByUserId(string userId)
        {
            try
            {
                var messages = await _messageService.GetMessagesByUserIdAsync(userId);
                
                if (!messages.Any())
                {
                    return NotFound($"No messages found for user with ID {userId}");
                }

                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}