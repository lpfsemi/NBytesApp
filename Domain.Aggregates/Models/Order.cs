using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Abstractions.Models;
using Domain.Events.Events;
using Domain.SharedKernel.Entities;

namespace Domain.Aggregates.Models
{
    // 聚合根实现：Order，显式实现 IOrder；会在创建时产生 OrderPlacedEvent
    public class Order : Entity<Guid>, IOrder, Domain.SharedKernel.IAggregateRoot
    {
        private readonly List<OrderItem> _items = new();
        private readonly List<DomainEventBase> _events = new();

        public IReadOnlyCollection<IOrderItem> Items => _items.AsReadOnly();
        public decimal TotalAmount => _items.Sum(i => i.UnitPrice * i.Quantity);
        public DateTime? PlacedOn { get; private set; }

        Guid IOrder.Id => Id;
        IReadOnlyCollection<IOrderItem> IOrder.Items => Items;
        decimal IOrder.TotalAmount => TotalAmount;
        DateTime? IOrder.PlacedOn => PlacedOn;

        public Order(IEnumerable<(string productName, int qty, decimal unitPrice)> items)
        {
            Id = Guid.NewGuid();
            foreach (var (p, q, up) in items)
            {
                if (string.IsNullOrWhiteSpace(p)) throw new ArgumentException("ProductName empty");
                if (q <= 0) throw new ArgumentException("Quantity must be positive");
                _items.Add(new OrderItem(p, q, up));
            }

            PlacedOn = DateTime.UtcNow;
            // 生成领域事件
            _events.Add(new OrderPlacedEvent(Id, TotalAmount));
        }

        // 内部聚合的订单项
        private class OrderItem : IOrderItem
        {
            public OrderItem(string productName, int qty, decimal unitPrice)
            {
                ProductName = productName;
                Quantity = qty;
                UnitPrice = unitPrice;
            }

            public string ProductName { get; }
            public int Quantity { get; }
            public decimal UnitPrice { get; }
        }

        public IReadOnlyCollection<DomainEventBase> DomainEvents => _events.AsReadOnly();
        public void ClearDomainEvents() => _events.Clear();
    }
}