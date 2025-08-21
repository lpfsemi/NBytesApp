using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Abstractions.Models
{
    public interface IOrder
    {
        Guid Id { get; }
        IReadOnlyCollection<IOrderItem> Items { get; }
        decimal TotalAmount { get; }
        DateTime? PlacedOn { get; }
    }
}
