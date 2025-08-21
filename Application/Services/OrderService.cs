using Application.Exceptions;
using Domain.Abstractions.DTOs;
using Domain.Abstractions.Interfaces;
using Domain.Specifications;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    // 应用层用例：在提交订单前执行库存预校验（通过 IInventoryService），然后调用仓储持久化
    public class OrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IInventoryService _inventoryService;

        public OrderService(IOrderRepository orderRepo, IInventoryService inventoryService)
        {
            _orderRepo = orderRepo;
            _inventoryService = inventoryService;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepo.GetAllAsync();
            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                TotalAmount = o.TotalAmount,
                PlacedOn = o.PlacedOn,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToArray()
            });
        }

        public async Task PlaceOrderAsync(Domain.Abstractions.DTOs.OrderForCreationDto dto)
        {
            // Application 层先行尝试预留库存（以便做补偿或回滚策略）
            // 如果任一产品预留失败，则释放已预留并抛出异常
            var reserved = new List<(string product, int qty)>();

            try
            {
                foreach (var it in dto.Items)
                {
                    var ok = await _inventoryService.TryReserveAsync(it.ProductName, it.Quantity);
                    if (!ok)
                    {
                        // 回滚已预留的库存
                        foreach (var r in reserved)
                        {
                            await _inventoryService.ReleaseAsync(r.product, r.qty);
                        }
                        //throw new System.InvalidOperationException($"Insufficient stock for {it.ProductName}");
                        // 抛出专用异常，供 UI 显示友好提示
                        throw new InventoryUnavailableException(it.ProductName, it.Quantity);
                    }
                    reserved.Add((it.ProductName, it.Quantity));
                }
            }
            catch (InventoryUnavailableException)
            {
                throw;
            }
            catch (Exception)
            {

                throw;
            }

            // 通过仓储持久化（仓储将构造聚合并发布事件）
            await _orderRepo.AddAsync(dto);

            // 成功后：Application 可选择不再释放库存（库存已被预留/扣减），或者触发后续流程
        }
    }
}