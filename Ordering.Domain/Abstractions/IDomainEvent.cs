using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Ordering.Domain.Abstractions
{
    //Marker interface for Domain Events
    //defines the metadata for all domain events
    public interface IDomainEvent : INotification
    {
        public Guid EventId=> Guid.NewGuid();
        public DateTime OccurredOn => DateTime.Now;
        public string EventType => GetType().AssemblyQualifiedName ?? string.Empty;

    }
}
