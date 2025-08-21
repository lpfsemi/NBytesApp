using System;

namespace Domain.Events.Events
{
    // 具体事件示例（聚合会实例化并抛出）
    public class ItemCreatedEvent : DomainEventBase
    {
        public Guid ItemId { get; }

        public ItemCreatedEvent(Guid itemId, string name)
        {
            ItemId = itemId;
            ProductName = name;
        }

        public string ProductName { get; }
        public int InitialStock { get; }
        public decimal UnitPrice { get; }

        public ItemCreatedEvent(string productName, int initialStock = 1, decimal unitPrice = 0)
        {
            ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
            InitialStock = initialStock;
            UnitPrice = unitPrice;

        }
    }
}