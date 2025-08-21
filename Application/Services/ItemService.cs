using Domain.Abstractions.DTOs;
using Domain.Abstractions.Events;
using Domain.Abstractions.Interfaces;
using Domain.Abstractions.Models;
using Domain.Events.Events;

namespace Application.Services
{
    public class ItemService
    {
        private readonly IItemRepository _repo;
        private readonly IDomainEventDispatcher? _dispatcher;

        public ItemService(IItemRepository repo, IDomainEventDispatcher? dispatcher = null)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _dispatcher = dispatcher;
        }

        public async Task<IEnumerable<ItemDto>> GetAllAsync(string? nameContains = null)
        {
            var items = await _repo.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(nameContains))
            {
                items = items.Where(i => i.Name != null && i.Name.Contains(nameContains, StringComparison.OrdinalIgnoreCase));
            }

            return items.Select(i => new ItemDto { Id = i.Id, Name = i.Name });
        }

        // 当新增 Item 时也往库存增加一条（默认数量）
        // 新增商品（带入库数量与单价）
        public async Task AddAsync(string name, int initialStock = 1, decimal unitPrice = 0m)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required", nameof(name));
            if (initialStock < 0) throw new ArgumentOutOfRangeException(nameof(initialStock));
            if (unitPrice < 0m) throw new ArgumentOutOfRangeException(nameof(unitPrice));

            // 这里我们只把基本 Item 持久化（IItem），并通过事件把初始库存与单价传给库存子系统
            var temp = new AnonymousItem(name);
            await _repo.AddAsync(temp);

            // 发布 ItemCreatedEvent，使库存处理器补库存并记录单价
            if (_dispatcher != null)
            {
                var ev = new ItemCreatedEvent(name, initialStock, unitPrice);
                await _dispatcher.DispatchAsync(ev);
            }

            Console.WriteLine($"[ItemService] Added item '{name}', stock={initialStock}, unitPrice={unitPrice}");
        }

        private class AnonymousItem : IItem
        {
            public AnonymousItem(string name)
            {
                Id = System.Guid.NewGuid();
                Name = name;
            }
            public System.Guid Id { get; }
            public string Name { get; }
        }
    }
}