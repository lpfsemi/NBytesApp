using Domain.Abstractions.DTOs;
using Domain.Abstractions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Abstractions.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<IOrder>> GetAllAsync();

        // 改为接收 DTO，避免 Application 需要构造聚合或匿名实现
        Task AddAsync(OrderForCreationDto order);
    }
}
