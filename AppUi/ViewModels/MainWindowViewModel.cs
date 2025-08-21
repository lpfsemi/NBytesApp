using Domain.Abstractions.DTOs;
using Application.Services;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using System.Globalization;

namespace Ui.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly ItemService _itemService;
        private readonly OrderService _orderService;

        public ObservableCollection<ItemDto> Items { get; } = new ObservableCollection<ItemDto>();
        public ObservableCollection<OrderDto> Orders { get; } = new ObservableCollection<OrderDto>();

        private string _newItemName = string.Empty;
        public string NewItemName
        {
            get => _newItemName;
            set => SetProperty(ref _newItemName, value);
        }

        // 新增：入库数量（UI 以字符串接收，内部转换为 int）
        private string _newItemInitialStock = "1";
        public string NewItemInitialStock
        {
            get => _newItemInitialStock;
            set => SetProperty(ref _newItemInitialStock, value);
        }

        // 新增：单价（字符串输入，内部解析为 decimal）
        private string _newItemUnitPrice = "0.00";
        public string NewItemUnitPrice
        {
            get => _newItemUnitPrice;
            set => SetProperty(ref _newItemUnitPrice, value);
        }

        private string _orderProductName = "First";
        public string OrderProductName
        {
            get => _orderProductName;
            set => SetProperty(ref _orderProductName, value);
        }

        private int _orderQuantity = 1;
        public int OrderQuantity
        {
            get => _orderQuantity;
            set => SetProperty(ref _orderQuantity, value);
        }

        // 新增 SelectedItem 属性并在 setter 中把 OrderProductName 赋值
        private ItemDto? _selectedItem;
        public ItemDto? SelectedItem
        {
            get => _selectedItem;
            set
            {
                SetProperty(ref _selectedItem, value);
                if (value != null) OrderProductName = value.Name;
            }
        }

        public ICommand AddItemCommand { get; }
        public ICommand PlaceOrderCommand { get; }

        public MainWindowViewModel(ItemService itemService, OrderService orderService)
        {
            _itemService = itemService;
            _orderService = orderService;

            AddItemCommand = new Prism.Commands.DelegateCommand(async () => await AddItemAsync());
            PlaceOrderCommand = new Prism.Commands.DelegateCommand(async () => await PlaceOrderAsync());

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            Items.Clear();
            var items = await _itemService.GetAllAsync();
            foreach (var it in items) Items.Add(it);

            Orders.Clear();
            var orders = await _orderService.GetAllAsync();
            foreach (var o in orders) Orders.Add(o);
        }

        private async Task AddItemAsync()
        {
            if (string.IsNullOrWhiteSpace(NewItemName)) return;

            if (!int.TryParse(NewItemInitialStock, NumberStyles.Integer, CultureInfo.InvariantCulture, out var stock) || stock < 0)
            {
                MessageBox.Show("入库数量请输入非负整数。", "输入错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(NewItemUnitPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out var price) || price < 0m)
            {
                MessageBox.Show("单价请输入非负数（例如 12.34）。", "输入错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await _itemService.AddAsync(NewItemName.Trim(), stock, price);

            NewItemName = string.Empty;
            NewItemInitialStock = "1";
            NewItemUnitPrice = "0.00";

            await LoadAsync();
        }

        private async Task PlaceOrderAsync()
        {
            if (string.IsNullOrWhiteSpace(OrderProductName) || OrderQuantity <= 0) return;

            var dto = new OrderForCreationDto();
            dto.Items.Add(new OrderItemForCreationDto
            {
                ProductName = OrderProductName,
                Quantity = OrderQuantity,
                UnitPrice = 1.0m
            });

            try
            {
                await _orderService.PlaceOrderAsync(dto);
                System.Console.WriteLine("[UI] PlaceOrderAsync succeeded");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Place order failed: {ex.Message}", "下单失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                System.Console.WriteLine($"[UI] PlaceOrder failed: {ex}");
            }

            OrderProductName = string.Empty;
            OrderQuantity = 1;
            await LoadAsync();
        }
    }
}