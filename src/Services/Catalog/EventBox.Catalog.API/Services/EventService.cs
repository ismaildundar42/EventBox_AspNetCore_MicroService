using EventBox.Catalog.API.DTOs;
using EventBox.Catalog.API.Entities;
using EventBox.Catalog.API.Settings;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Text.Json;

namespace EventBox.Catalog.API.Services
{
    public class EventService : IEventService
    {
        private readonly IMongoCollection<Event> _eventsCollection;
        private readonly IDistributedCache _cache;
        private const string AllEventsCacheKey = "catalog:events:all";

        public EventService(IOptions<MongoDbSettings> mongoSettings, IDistributedCache cache)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _eventsCollection = database.GetCollection<Event>(mongoSettings.Value.EventsCollectionName);
            _cache = cache;
        }
        public async Task<EventResponseDto> CreateEventAsync(CreateEventDto dto)
        {
            var newEvent = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                City = dto.City,
                Venue = dto.Venue,
                EventDateUtc = dto.EventDateUtc,
                Price = dto.Price,
                TotalCapacity = dto.TotalCapacity,
                AvailableTickets = dto.TotalCapacity,
                ImageUrl = dto.ImageUrl,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _eventsCollection.InsertOneAsync(newEvent);

            // Cache Invalidation: Yeni etkinlik eklendiği için eski liste önbelleğini temizle
            await _cache.RemoveAsync(AllEventsCacheKey);

            return MapToDto(newEvent);
        }

        public async Task<bool> DeleteEventAsync(string id)
        {
            var result = await _eventsCollection.DeleteOneAsync(e => e.Id == id);

            if (result.DeletedCount > 0)
            {
                await _cache.RemoveAsync(AllEventsCacheKey);
                return true;
            }

            return false;
        }

        public async Task<List<EventResponseDto>> GetAllEventsAsync()
        {
            // 1. Önce Redis Cache'e bak (Cache Hit kontrolü)
            var cachedJson = await _cache.GetStringAsync(AllEventsCacheKey);
            if (!string.IsNullOrEmpty(cachedJson))
            {
                return JsonSerializer.Deserialize<List<EventResponseDto>>(cachedJson) ?? [];
            }

            // 2. Cache'de yoksa MongoDB'den çek (Cache Miss)
            var events = await _eventsCollection
                .Find(_ => true)
                .SortBy(e => e.EventDateUtc)
                .ToListAsync();

            var responseList = events.Select(MapToDto).ToList();

            // 3. Sonucu 5 dakikalık ömürle (TTL) Redis'e yaz
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };

            await _cache.SetStringAsync(
                AllEventsCacheKey,
                JsonSerializer.Serialize(responseList),
                cacheOptions);

            return responseList;
        }

        public async Task<EventResponseDto?> GetEventByIdAsync(string id)
        {
            var ev = await _eventsCollection.Find(e => e.Id == id).FirstOrDefaultAsync();
            return ev is null ? null : MapToDto(ev);
        }

        public async Task<bool> UpdateEventAsync(string id, UpdateEventDto dto)
        {
            var update = Builders<Event>.Update
            .Set(e => e.Title, dto.Title)
            .Set(e => e.Description, dto.Description)
            .Set(e => e.Category, dto.Category)
            .Set(e => e.City, dto.City)
            .Set(e => e.Venue, dto.Venue)
            .Set(e => e.EventDateUtc, dto.EventDateUtc)
            .Set(e => e.Price, dto.Price)
            .Set(e => e.TotalCapacity, dto.TotalCapacity)
            .Set(e => e.AvailableTickets, dto.AvailableTickets)
            .Set(e => e.ImageUrl, dto.ImageUrl);

            var result = await _eventsCollection.UpdateOneAsync(e => e.Id == id, update);

            if (result.ModifiedCount > 0)
            {
                await _cache.RemoveAsync(AllEventsCacheKey);
                return true;
            }

            return false;
        }
        private static EventResponseDto MapToDto(Event ev) => new()
        {
            Id = ev.Id,
            Title = ev.Title,
            Description = ev.Description,
            Category = ev.Category,
            City = ev.City,
            Venue = ev.Venue,
            EventDateUtc = ev.EventDateUtc,
            Price = ev.Price,
            TotalCapacity = ev.TotalCapacity,
            AvailableTickets = ev.AvailableTickets,
            ImageUrl = ev.ImageUrl
        };
    }
}
