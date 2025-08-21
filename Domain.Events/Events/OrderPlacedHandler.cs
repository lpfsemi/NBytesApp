using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Domain.Events.Events;
using System;

namespace Infrastructure.Events
{
    // 示例异步处理器：订阅聚合发布的 OrderPlacedEvent（通过 DomainEventNotification）
    public class OrderPlacedHandler : INotificationHandler<DomainEventNotification>
    {
        public Task Handle(DomainEventNotification notification, CancellationToken cancellationToken)
        {
            if (notification.DomainEvent is OrderPlacedEvent ev)
            {
                // 真实系统可以把消息发送到外部队列、邮件系统、记账系统等
                Console.WriteLine($"[OrderPlacedHandler] Order {ev.OrderId} placed. Total={ev.TotalAmount}");
            }

            return Task.CompletedTask;
        }
    }
}