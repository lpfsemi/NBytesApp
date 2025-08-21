using System;
using System.Linq;
using System.Linq.Expressions;
using Domain.Abstractions.Models;

namespace Domain.Specifications
{
    // 规格：订单必须包含至少一项且数量均为正（示例）
    public class OrderCanBePlacedSpecification : SpecificationBase<IOrder>
    {
        public override Expression<Func<IOrder, bool>> ToExpression()
        {
            return order => order.Items != null
                            && order.Items.Any()
                            && order.Items.All(i => i.Quantity > 0);
        }
    }
}