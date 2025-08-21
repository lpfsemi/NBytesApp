using System.Threading.Tasks;

namespace Domain.Abstractions.Interfaces
{
    // 库存契约（扩展）：预留、释放、补货与可用量查询
    public interface IInventoryService
    {
        // 尝试预留库存（成功返回 true）
        Task<bool> TryReserveAsync(string productName, int quantity);

        // 释放已预留库存（补偿/取消）
        Task ReleaseAsync(string productName, int quantity);

        // 增加库存（补货），用于 ItemCreated 事件处理
        Task AddStockAsync(string productName, int quantity,decimal uintPrice);

        // 查询可用库存数量（可选，UI/监控使用）
        Task<int> GetAvailableAsync(string productName);
    }
}