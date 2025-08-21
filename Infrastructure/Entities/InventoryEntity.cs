namespace Infrastructure.Entities
{
    // 主键使用 ProductName，简单示例。可改为 Id 主键根据需要扩展
    public class InventoryEntity
    {
        public string ProductName { get; set; } = null!;
        public int Stock { get; set; }
        public decimal UnitPrice { get; set; }
    }
}