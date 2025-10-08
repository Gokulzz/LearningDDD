using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Domain.Abstractions
{
    //Generic interface for Aggregate Root entities
    //contains entity and domain event related properties and methods
    public interface IAggregate<T> : IEntity<T>, IAggregate where T : notnull
    {

    }
   public interface IAggregate
    {
        IReadOnlyList<IDomainEvent> DomainEvents { get; }
        IDomainEvent[] ClearDomainEvents();
    }
}
