using System;

namespace Domain.Abstractions.Models
{
    // 对外契约：只暴露只读属性
    public interface IItem
    {
        Guid Id { get; }
        string Name { get; }
    }
}