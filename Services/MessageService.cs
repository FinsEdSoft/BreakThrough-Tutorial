using BreakThroughAPI.Models;
using BreakThroughAPI.Configuration;
using BreakThroughAPI.Exceptions;
using MongoDB.Driver;
using Microsoft.Extensions.Options;

namespace BreakThroughAPI.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMongoCollection<User> _users;

        public MessageService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _users = database.GetCollection<User>("users");
        }

        public async Task<IEnumerable<UserMessage>> GetMessagesByUserIdAsync(string userId)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new BadRequestException("User ID cannot be null or empty.");
            }

            // Find the user by ID
            var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();

            // Throw exception if user not found
            if (user == null)
            {
                throw new UserNotFoundException(userId);
            }

            // Throw exception if user has no messages
            if (user.UserMessages == null || !user.UserMessages.Any())
            {
                throw new UserNotFoundException(userId, $"User with ID '{userId}' exists but has no messages.");
            }

            // Return the user's messages sorted by order
            var sortedMessages = user.UserMessages.OrderBy(m => m.Order).ToList();
            return sortedMessages;
        }
    }
}