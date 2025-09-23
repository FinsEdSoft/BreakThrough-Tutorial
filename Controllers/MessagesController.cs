using BreakThroughAPI.Models;
using BreakThroughAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BreakThroughAPI.Controllers
{
    /// <summary>
    /// Controller for managing user messages
    /// </summary>
    [ApiController]
    [Route("api/[controller]")] // Route: api/messages/user/{userId}
    [Authorize] // Require authentication for all endpoints
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        /// <summary>
        /// Initializes a new instance of the MessagesController
        /// </summary>
        /// <param name="messageService">Message service dependency</param>
        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        /// <summary>
        /// Get all messages for a specific user
        /// </summary>
        /// <param name="userId">The unique identifier of the user</param>
        /// <returns>A collection of user messages</returns>
        /// <response code="200">Returns the user's messages</response>
        /// <response code="401">If the user is not authenticated</response>
        /// <response code="404">If the user is not found or has no messages</response>
        /// <response code="500">If there's an internal server error</response>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(IEnumerable<UserMessage>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<UserMessage>>> GetMessagesByUserId(string userId)
        {
            var messages = await _messageService.GetMessagesByUserIdAsync(userId);
            return Ok(messages);
        }
    }
}