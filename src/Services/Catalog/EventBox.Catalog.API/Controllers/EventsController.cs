using EventBox.Catalog.API.DTOs;
using EventBox.Catalog.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventBox.Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEvent()
        {
            var values = await _eventService.GetAllEventsAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(string id)
        {
            var value = await _eventService.GetEventByIdAsync(id);
            if(value == null)
            {
                return NotFound(new { Message = "Etkinlik bulunamadı." });
            }
            return Ok(value);
        }
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateEvent(CreateEventDto createEventDto)
        {
            await _eventService.CreateEventAsync(createEventDto);
            return Ok("Event başarılı bir şekilde eklenmiştir!");
        }
        [Authorize(Roles ="Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(string id,UpdateEventDto updateEventDto)
        {
            await _eventService.UpdateEventAsync(id, updateEventDto);
            return Ok("Event başarılı bir şekilde güncellenmiştir!");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(string id)
        {
            var deleted = await _eventService.DeleteEventAsync(id);
            if (!deleted)
                return NotFound(new { Message = "Silinecek etkinlik bulunamadı." });

            return NoContent();

        }
    }
}
