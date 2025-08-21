using System.Collections.Generic;

namespace Domain.Abstractions.DTOs
{
    public class OrderForCreationDto
    {
        public List<OrderItemForCreationDto> Items { get; set; } = new();
    }

    public class OrderItemForCreationDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}