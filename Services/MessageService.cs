using BreakThroughAPI.Models;
using BreakThroughAPI.Configuration;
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
            // Find the user by ID
            var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();

            // Return the user's messages sorted by order
            var sortedMessages = user.UserMessages.OrderBy(m => m.Order).ToList();
            return sortedMessages;
        }
    }
}