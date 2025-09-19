using BreakThroughAPI.Models;

namespace BreakThroughAPI.Services
{
    public interface IMessageService
    {
        Task<IEnumerable<UserMessage>> GetMessagesByUserIdAsync(string userId);
    }
}