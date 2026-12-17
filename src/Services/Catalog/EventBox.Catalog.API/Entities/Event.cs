using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EventBox.Catalog.API.Entities
{
    public class Event
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Konser, Tiyatro, Teknoloji, Spor
        public string City { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime EventDateUtc { get; set; }


        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        public int TotalCapacity { get; set; }
        public int AvailableTickets { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
