using System.Collections.Generic;
using System.Linq;

namespace Domain.SharedKernel.ValueObjects
{
    public abstract class ValueObject
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public override bool Equals(object? obj)
        {
            if (obj == null || obj.GetType() != GetType()) return false;
            var vo = (ValueObject)obj;
            return GetEqualityComponents().SequenceEqual(vo.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents().Aggregate(1, (current, o) =>
            {
                unchecked { return (current * 23) + (o?.GetHashCode() ?? 0); }
            });
        }
    }
}