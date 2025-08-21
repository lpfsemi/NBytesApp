using System;

namespace Domain.Abstractions.DTOs
{
    public class ItemDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
    }
}