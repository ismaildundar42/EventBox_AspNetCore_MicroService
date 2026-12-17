using EventBox.Catalog.API.DTOs;

namespace EventBox.Catalog.API.Services
{
    public interface IEventService
    {
        Task<List<EventResponseDto>> GetAllEventsAsync();
        Task<EventResponseDto?> GetEventByIdAsync(string id);
        Task<EventResponseDto> CreateEventAsync(CreateEventDto dto);
        Task<bool> UpdateEventAsync(string id, UpdateEventDto dto);
        Task<bool> DeleteEventAsync(string id);
    }
}
