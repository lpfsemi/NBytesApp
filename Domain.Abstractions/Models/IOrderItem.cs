using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Abstractions.Models
{
    public interface IOrderItem
    {
        string ProductName { get; }
        int Quantity { get; }
        decimal UnitPrice { get; }
    }
}
