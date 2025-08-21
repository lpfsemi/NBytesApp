using System;
using System.Collections.Generic;

namespace Infrastructure.Entities
{
    public class OrderEntity
    {
        public Guid Id { get; set; }
        public DateTime PlacedOn { get; set; }
        public decimal TotalAmount { get; set; }

        public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();
    }
}