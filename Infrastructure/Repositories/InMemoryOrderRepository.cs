using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Abstractions.Interfaces;
using Domain.Abstractions.Models;
using Domain.Aggregates.Models;
using Domain.Abstractions.DTOs;
using Domain.Abstractions.Events;

namespace Infrastructure.Repositories
{
    // 仓储实现：接收 DTO、构造聚合、持久化并通过 IDomainEventDispatcher 发布事件
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();
        private readonly IDomainEventDispatcher? _dispatcher;
        private readonly IInventoryService _inventoryService;

        // 现在依赖于 IInventoryService（抽象），而不是具体实现类
        public InMemoryOrderRepository(IInventoryService inventoryService, IDomainEventDispatcher? dispatcher = null)
        {
            _inventoryService = inventoryService;
            _dispatcher = dispatcher;

            // 初始化示例订单
           // _orders.Add(new Order(new[] { ("First", 1, 1.0m) }));
        }

        public Task<IEnumerable<IOrder>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<IOrder>>(_orders.ToList());
        }

        public async Task AddAsync(OrderForCreationDto orderDto)
        {
            // 构造聚合（也可在更复杂系统中通过工厂）
            var items = orderDto.Items.Select(i => (i.ProductName, i.Quantity, i.UnitPrice));

            // NOTE: 这里不进行库存预留；Application 层已在 PlaceOrderAsync 做了预校验/预留
            var agg = new Order(items);

            _orders.Add(agg);

            // 发布聚合产生的领域事件（通过注入的 dispatcher -> MediatR）
            if (_dispatcher != null)
            {
                foreach (var ev in agg.DomainEvents)
                {
                    if (ev is Domain.Abstractions.Events.IDomainEvent de)
                    {
                        await _dispatcher.DispatchAsync(de);
                    }
                }
                agg.ClearDomainEvents();
            }
        }
    }
}