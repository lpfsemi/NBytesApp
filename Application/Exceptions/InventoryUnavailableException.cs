using System;

namespace Application.Exceptions
{
    /// <summary>
    /// 表示在尝试预留库存时库存不足的业务异常。
    /// 包含发生不足的商品名与请求数量，便于上层呈现友好提示或做额外处理。
    /// </summary>
    public class InventoryUnavailableException : Exception
    {
        public string ProductName { get; }
        public int RequestedQuantity { get; }

        public InventoryUnavailableException() { }

        public InventoryUnavailableException(string message) : base(message) { }

        public InventoryUnavailableException(string productName, int requestedQuantity)
            : base($"Insufficient stock for product '{productName}', requested {requestedQuantity}.")
        {
            ProductName = productName;
            RequestedQuantity = requestedQuantity;
        }

        public InventoryUnavailableException(string message, Exception inner) : base(message, inner) { }
    }
}