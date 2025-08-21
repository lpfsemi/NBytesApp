using System;

namespace Infrastructure.Entities
{
    public class ItemEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}