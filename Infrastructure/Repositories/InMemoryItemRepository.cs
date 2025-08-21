using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Abstractions.Interfaces;
using Domain.Abstractions.Models;
using Domain.Abstractions.Events;

namespace Infrastructure.Repositories
{
    // 保持原有 InMemoryItemRepository（不直接负责携带数量/单价事件），Console 输出用于调试
    public class InMemoryItemRepository : IItemRepository
    {
        private readonly List<IItem> _items = new();
        private readonly IDomainEventDispatcher? _dispatcher;

        public InMemoryItemRepository(IDomainEventDispatcher? dispatcher = null)
        {
            _dispatcher = dispatcher;

            _items.Add(new AnonymousItem("First"));
            _items.Add(new AnonymousItem("Second"));
        }

        public Task<IEnumerable<IItem>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<IItem>>(_items.ToList());
        }

        public Task AddAsync(IItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            _items.Add(item);

            Console.WriteLine($"[InMemoryItemRepository] Item added: {item.Name} (Id={item.Id})");
            return Task.CompletedTask;
        }

        private class AnonymousItem : IItem
        {
            public AnonymousItem(string name)
            {
                Id = Guid.NewGuid();
                Name = name;
            }

            public Guid Id { get; }
            public string Name { get; }
        }
    }
}