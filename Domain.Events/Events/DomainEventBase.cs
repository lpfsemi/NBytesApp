using System;
using Domain.Abstractions.Events;

namespace Domain.Events.Events
{
    // 事件基类，引用 Abstractions 的 IDomainEvent
    public abstract class DomainEventBase : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}