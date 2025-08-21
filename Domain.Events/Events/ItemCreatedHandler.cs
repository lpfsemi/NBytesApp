using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Domain.Abstractions.Events;
using Domain.Events.Events;
using Domain.Abstractions.Interfaces;
using System;

namespace Infrastructure.Events
{
    // 处理 ItemCreatedEvent：把事件映射到库存补货逻辑
    public class ItemCreatedHandler : INotificationHandler<DomainEventNotification>
    {
        private readonly IInventoryService _inventoryService;

        public ItemCreatedHandler(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        }

        public async Task Handle(DomainEventNotification notification, CancellationToken cancellationToken)
        {
            if (notification.DomainEvent is ItemCreatedEvent ev)
            {
               // 将初始库存与单价加入库存服务（可记录单价或用于后续判断）
                await _inventoryService.AddStockAsync(ev.ProductName, ev.InitialStock, ev.UnitPrice);
                Console.WriteLine($"[ItemCreatedHandler] Added stock for {ev.ProductName}: qty={ev.InitialStock}, unitPrice={ev.UnitPrice}");
            }
        }
    }
}