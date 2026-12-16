using System;
using System.Collections.Generic;
using System.Text;

namespace EventBox.Contracts.Events
{
    public record TicketReservedEvent
    {
        public Guid EventId { get; init; } = Guid.NewGuid();
        public Guid CatalogEventId { get; init; }
        public string EventTitle { get; init; } = string.Empty;
        public string UserId { get; init; } = string.Empty;
        public string UserEmail { get; init; } = string.Empty;
        public int Quantity { get; init; }
        public decimal TotalPrice { get; init; }
        public DateTime ReservedAtUtc { get; init; } = DateTime.UtcNow;
    }
}
