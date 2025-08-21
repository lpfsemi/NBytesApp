using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events.Events
{
    public class OrderPlacedEvent : DomainEventBase
    {
        public Guid OrderId { get; }
        public decimal TotalAmount { get; }

        public OrderPlacedEvent(Guid orderId, decimal totalAmount)
        {
            OrderId = orderId;
            TotalAmount = totalAmount;
        }
    }
}
