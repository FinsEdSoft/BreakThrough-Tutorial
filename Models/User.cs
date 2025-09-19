using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BreakThroughAPI.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("gender")]
    public string Gender { get; set; } = string.Empty;

    [BsonElement("timezone")]
    public string Timezone { get; set; } = string.Empty;

    [BsonElement("passwordHash")]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("userMessages")]
    public List<UserMessage> UserMessages { get; set; } = new List<UserMessage>();

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }
}