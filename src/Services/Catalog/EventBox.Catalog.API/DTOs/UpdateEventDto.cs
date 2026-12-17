using System.ComponentModel.DataAnnotations;

namespace EventBox.Catalog.API.DTOs
{
    public class UpdateEventDto
    {
        [Required, MinLength(3)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Venue { get; set; } = string.Empty;

        [Required]
        public DateTime EventDateUtc { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(1, 100000)]
        public int TotalCapacity { get; set; }

        [Range(0, 100000)]
        public int AvailableTickets { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
    }
}
