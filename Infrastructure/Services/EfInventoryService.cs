using System;
using System.Threading.Tasks;
using Domain.Abstractions.Interfaces;
using Infrastructure.Data;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    // 基于 EF 的库存实现（并发控制使用数据库事务 / 乐观锁）
    public class EfInventoryService : IInventoryService
    {
        private readonly AppDbContext _db;

        public EfInventoryService(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<bool> TryReserveAsync(string productName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

            // 使用事务确保读取与写入一致（简单实现）
            using var tx = await _db.Database.BeginTransactionAsync();
            var inv = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductName == productName);
            if (inv == null || inv.Stock < quantity)
            {
                await tx.RollbackAsync();
                return false;
            }

            inv.Stock -= quantity;
            _db.Inventories.Update(inv);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return true;
        }

        public async Task ReleaseAsync(string productName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

            var inv = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductName == productName);
            if (inv == null)
            {
                inv = new InventoryEntity { ProductName = productName, Stock = quantity, UnitPrice = 0m };
                _db.Inventories.Add(inv);
            }
            else
            {
                inv.Stock += quantity;
                _db.Inventories.Update(inv);
            }
            await _db.SaveChangesAsync();
        }

        public async Task AddStockAsync(string productName, int quantity, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (unitPrice < 0m) throw new ArgumentOutOfRangeException(nameof(unitPrice));

            var inv = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductName == productName);
            if (inv == null)
            {
                inv = new InventoryEntity { ProductName = productName, Stock = quantity, UnitPrice = unitPrice };
                _db.Inventories.Add(inv);
            }
            else
            {
                inv.Stock += quantity;
                inv.UnitPrice = unitPrice; // 或者根据业务做加权平均
                _db.Inventories.Update(inv);
            }
            await _db.SaveChangesAsync();
        }

        public async Task<int> GetAvailableAsync(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
            var inv = await _db.Inventories.AsNoTracking().FirstOrDefaultAsync(i => i.ProductName == productName);
            return inv?.Stock ?? 0;
        }
    }
}