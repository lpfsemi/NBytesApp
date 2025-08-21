using System.Threading.Tasks;

namespace Domain.Abstractions.Events
{
    // 事件调度器契约（由 Infrastructure 实现）
    public interface IDomainEventDispatcher
    {
        Task DispatchAsync(IDomainEvent domainEvent);
    }
}