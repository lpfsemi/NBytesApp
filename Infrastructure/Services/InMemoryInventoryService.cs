using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Domain.Abstractions.Interfaces;

namespace Infrastructure.Services
{
    // In-memory implementation of IInventoryService.
    // 支持：TryReserveAsync / ReleaseAsync / AddStockAsync(包含单价) / GetAvailableAsync
    public class InMemoryInventoryService : IInventoryService
    {
        // 存量与单价的元组 (stock, unitPrice)
        private readonly ConcurrentDictionary<string, (int stock, decimal unitPrice)> _stock
            = new(StringComparer.OrdinalIgnoreCase);

        public InMemoryInventoryService()
        {
            // 初始化示例数据（含单价）
            _stock["First"] = (10, 1.0m);
            _stock["Second"] = (5, 2.5m);
        }

        // 尝试预留库存，原子操作：只有当可用量 >= qty 时才扣减并返回 true
        public Task<bool> TryReserveAsync(string productName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

            // 尝试原子更新：循环直到成功或发现库存不足
            while (true)
            {
                if (!_stock.TryGetValue(productName, out var current))
                {
                    // 未找到商品视为库存0
                    return Task.FromResult(false);
                }

                if (current.stock < quantity)
                {
                    return Task.FromResult(false);
                }

                var newValue = (current.stock - quantity, current.unitPrice);

                // TryUpdate 比较的是整个元组；如果并发未修改则更新成功
                if (_stock.TryUpdate(productName, newValue, current))
                {
                    return Task.FromResult(true);
                }

                // 否则重试
            }
        }

        // 释放已预留库存（增加回去）
        public Task ReleaseAsync(string productName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

            _stock.AddOrUpdate(
                productName,
                (quantity, 0m), // 如果不存在则创建，单价为0（可根据业务调整）
                (_, old) => (old.stock + quantity, old.unitPrice)
            );

            return Task.CompletedTask;
        }

        // 新增/补充库存，同时记录单价（如果已有单价则用传入单价覆盖当前单价）
        public Task AddStockAsync(string productName, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (unitPrice < 0m) throw new ArgumentOutOfRangeException(nameof(unitPrice));

            _stock.AddOrUpdate(
                productName,
                (quantity, unitPrice),
                (_, old) => (old.stock + quantity, unitPrice)
            );

            return Task.CompletedTask;
        }

        // 查询可用数量
        public Task<int> GetAvailableAsync(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));

            if (_stock.TryGetValue(productName, out var cur))
                return Task.FromResult(cur.stock);

            return Task.FromResult(0);
        }
    }
}