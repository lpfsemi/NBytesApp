using System;
using System.Collections.Generic;
using Domain.Abstractions.Models;
using Domain.Events.Events;
using Domain.SharedKernel.Entities;

namespace Domain.Aggregates.Models
{
    // 聚合根实现：显式实现 IItem（Abstractions）
    public class Item : Entity<Guid>, IItem, Domain.SharedKernel.IAggregateRoot
    {
        private readonly List<Domain.Events.Events.DomainEventBase> _events = new();

        public string Name { get; private set; }

        Guid IItem.Id => Id;
        string IItem.Name => Name;

        public Item(string name)
        {
            Id = Guid.NewGuid();
            Name = name ?? throw new ArgumentNullException(nameof(name));
            _events.Add(new ItemCreatedEvent(Id, Name));
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException(nameof(newName));
            Name = newName;
            // 可以加入更多事件
        }

        public IReadOnlyCollection<Domain.Events.Events.DomainEventBase> DomainEvents => _events.AsReadOnly();
        public void ClearDomainEvents() => _events.Clear();
    }
}