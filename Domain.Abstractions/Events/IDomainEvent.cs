using System;

namespace Domain.Abstractions.Events
{
    // 领域事件契约（放在 Abstractions 使上层可见）
    public interface IDomainEvent
    {
        DateTime OccurredOn { get; }
    }
}