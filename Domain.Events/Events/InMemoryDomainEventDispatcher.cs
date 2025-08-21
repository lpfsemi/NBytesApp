using System.Threading.Tasks;
using Domain.Abstractions.Events;
using MediatR;

namespace Infrastructure.Events
{
    // IDomainEventDispatcher 的 MediatR 适配器：把 IDomainEvent 包装成 DomainEventNotification 并通过 IMediator.Publish 分发
    public class InMemoryDomainEventDispatcher : Domain.Abstractions.Events.IDomainEventDispatcher
    {
        private readonly IMediator _mediator;

        public InMemoryDomainEventDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task DispatchAsync(Domain.Abstractions.Events.IDomainEvent domainEvent)
        {
            return _mediator.Publish(new DomainEventNotification(domainEvent));
        }
    }
}