namespace EventBox.Catalog.API.DTOs
{
    public class EventResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime EventDateUtc { get; set; }
        public decimal Price { get; set; }
        public int TotalCapacity { get; set; }
        public int AvailableTickets { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
