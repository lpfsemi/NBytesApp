using MediatR;
using Domain.Abstractions.Events;

namespace Infrastructure.Events
{
    // 把抽象领域事件包成 MediatR 的通知（INotification）
    public class DomainEventNotification : INotification
    {
        public IDomainEvent DomainEvent { get; }

        public DomainEventNotification(IDomainEvent domainEvent)
        {
            DomainEvent = domainEvent;
        }
    }
}