using System;
using System.Collections.Generic;

namespace Domain.SharedKernel.Entities
{
    public abstract class Entity<TId>
    {
        public TId Id { get; protected set; } = default!;

        private int? _requestedHashCode;

        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is Entity<TId> other)) return false;
            if (ReferenceEquals(this, other)) return true;
            if (IsTransient() || other.IsTransient()) return false;
            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        public bool IsTransient() => EqualityComparer<TId>.Default.Equals(Id, default!);

        public override int GetHashCode()
        {
            if (!_requestedHashCode.HasValue) _requestedHashCode = IsTransient() ? base.GetHashCode() : Id!.GetHashCode() ^ 31;
            return _requestedHashCode.Value;
        }

        public static bool operator ==(Entity<TId>? a, Entity<TId>? b) => Equals(a, b);
        public static bool operator !=(Entity<TId>? a, Entity<TId>? b) => !(a == b);
    }
}