using Domain.Abstractions.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Abstractions.Interfaces
{
    // 仓储接口使用契约 IItem，避免引用聚合具体实现
    public interface IItemRepository
    {
        Task<IEnumerable<IItem>> GetAllAsync();
        Task AddAsync(IItem item);
    }
}