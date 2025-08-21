using System;
using System.Collections.Generic;

namespace Domain.Abstractions.DTOs
{
    public class OrderDto
    {
        public Guid Id { get; init; }
        public decimal TotalAmount { get; init; }
        public DateTime? PlacedOn { get; init; }
        public IEnumerable<OrderItemDto> Items { get; init; } = Array.Empty<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public string ProductName { get; init; } = string.Empty;
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
    }
}