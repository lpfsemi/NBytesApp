using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Abstractions.Interfaces;
using Domain.Abstractions.Models;
using Infrastructure.Data;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EfItemRepository : IItemRepository
    {
        private readonly AppDbContext _db;

        public EfItemRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<IItem>> GetAllAsync()
        {
            var items = await _db.Items.AsNoTracking().ToListAsync();
            return items.Select(i => new AnonymousItem(i.Id, i.Name)).ToList();
        }

        public async Task AddAsync(IItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            var entity = new ItemEntity { Id = item.Id, Name = item.Name };
            _db.Items.Add(entity);
            await _db.SaveChangesAsync();
        }

        private class AnonymousItem : IItem
        {
            public AnonymousItem(Guid id, string name)
            {
                Id = id;
                Name = name;
            }

            public Guid Id { get; }
            public string Name { get; }
        }
    }
}