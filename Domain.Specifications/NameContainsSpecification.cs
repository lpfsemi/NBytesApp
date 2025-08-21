using System;
using System.Linq.Expressions;
using Domain.Abstractions.Models;

namespace Domain.Specifications
{
    public class NameContainsSpecification : SpecificationBase<IItem>
    {
        private readonly string _substring;

        public NameContainsSpecification(string substring)
        {
            _substring = substring ?? throw new ArgumentNullException(nameof(substring));
        }

        public override Expression<Func<IItem, bool>> ToExpression()
        {
            return item => item.Name != null && item.Name.Contains(_substring, StringComparison.OrdinalIgnoreCase);
        }
    }
}