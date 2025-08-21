using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Abstractions.Interfaces;
using Domain.Abstractions.Models;
using Domain.Abstractions.DTOs;
using Infrastructure.Data;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EfOrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;

        public EfOrderRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<IOrder>> GetAllAsync()
        {
            var orders = await _db.Orders
                .Include(o => o.Items)
                .AsNoTracking()
                .ToListAsync();

            return orders.Select(o => MapToDomainOrder(o)).ToList();
        }

        public async Task AddAsync(Domain.Abstractions.DTOs.OrderForCreationDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var entity = new OrderEntity
            {
                Id = Guid.NewGuid(),
                PlacedOn = DateTime.UtcNow,
                Items = dto.Items.Select(i => new OrderItemEntity
                {
                    Id = Guid.NewGuid(),
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };
            entity.TotalAmount = entity.Items.Sum(it => it.UnitPrice * it.Quantity);

            _db.Orders.Add(entity);
            await _db.SaveChangesAsync();
        }

        private IOrder MapToDomainOrder(OrderEntity e)
        {
            return new AnonymousOrder(e);
        }

        private class AnonymousOrder : Domain.Abstractions.Models.IOrder
        {
            private readonly List<Domain.Abstractions.Models.IOrderItem> _items = new();

            public AnonymousOrder(OrderEntity e)
            {
                Id = e.Id;
                PlacedOn = e.PlacedOn;
                foreach (var it in e.Items)
                {
                    _items.Add(new AnonymousItem(it.ProductName, it.Quantity, it.UnitPrice));
                }
            }

            public Guid Id { get; }
            public IReadOnlyCollection<Domain.Abstractions.Models.IOrderItem> Items => _items.AsReadOnly();
            public decimal TotalAmount => _items.Sum(i => i.UnitPrice * i.Quantity);
            public DateTime? PlacedOn { get; }

            private class AnonymousItem : Domain.Abstractions.Models.IOrderItem
            {
                public AnonymousItem(string p, int q, decimal up)
                {
                    ProductName = p;
                    Quantity = q;
                    UnitPrice = up;
                }

                public string ProductName { get; }
                public int Quantity { get; }
                public decimal UnitPrice { get; }
            }
        }
    }
}