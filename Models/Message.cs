using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BreakThroughAPI.Models
{
    public class Message
    {
        [BsonId] // Marks this property as the MongoDB _id
        [BsonRepresentation(BsonType.ObjectId)] // Converts ObjectId to string automatically
        public string Id { get; set; } = string.Empty;

        [BsonElement("content")] // Maps to the "content" field in your documents
        public string Content { get; set; } = string.Empty;

        [BsonElement("textContent")]
        public string textContent { get; set; } = string.Empty;

        [BsonElement("order")] // Maps to the "order" field in your documents
        public int Order { get; set; }
    }
}