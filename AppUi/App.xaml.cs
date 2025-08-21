using Application.Services;
using Domain.Abstractions.Events;
using Domain.Abstractions.Interfaces;
using Infrastructure.Data;
using Infrastructure.Events;
using Infrastructure.Repositories;
using Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using Prism.DryIoc;
using Prism.Ioc;
using System;
using System.Windows;
using Ui.ViewModels;
using Ui.Views;

namespace Ui
{
    public partial class App : PrismApplication
    {
        private ServiceProvider? _serviceProvider;

        protected override Window CreateShell() => Container.Resolve<MainWindow>();

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // Build a Microsoft DI container for MediatR and handlers (Infrastructure assembly)
            var services = new ServiceCollection();

            // 1) 注册 Logging（必须），并添加 Console provider（可选）
            services.AddLogging(builder => builder.AddConsole());

            // 注册 DbContext（SQLite 数据库文件 app.db）
            var connectionString = "Data Source=app.db";
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(connectionString));

            // 注册 EF 实现的服务到 Microsoft DI（供 MediatR 等使用）
            services.AddScoped<IItemRepository, EfItemRepository>();
            services.AddScoped<IOrderRepository, EfOrderRepository>();
            services.AddScoped<IInventoryService, EfInventoryService>();

           // services.AddSingleton<IInventoryService, InMemoryInventoryService>();
            // 2) 注册 MediatR，扫描 Infrastructure assembly 中的处理器
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Infrastructure.Events.ItemCreatedHandler).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Infrastructure.Events.OrderPlacedHandler).Assembly));

            _serviceProvider = services.BuildServiceProvider();

            // 在启动时应用 EF migrations（自动迁移策略）
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                //db.Database.Migrate(); // 需要 Microsoft.EntityFrameworkCore.Relational 包（已包含）
                db.Database.EnsureCreated(); // 简单起见，使用 EnsureCreated
            }

            // 从 serviceProvider 获取 IMediator
            var mediator = _serviceProvider.GetRequiredService<IMediator>();

            // Register the DomainEventDispatcher (adapter to MediatR) into Prism container
            containerRegistry.RegisterInstance<IDomainEventDispatcher>(new InMemoryDomainEventDispatcher(mediator));

            // To keep a single instance between MediatR provider and Prism container, register the same IInventoryService instance in Prism:
            // 将 db 与服务注入到 Prism / DryIoc 中（以便 ViewModel 通过容器解析）
            containerRegistry.RegisterInstance(_serviceProvider.GetRequiredService<IInventoryService>());
            containerRegistry.RegisterInstance(_serviceProvider.GetRequiredService<IItemRepository>());
            containerRegistry.RegisterInstance(_serviceProvider.GetRequiredService<IOrderRepository>());

            // Items
          //  containerRegistry.RegisterSingleton<IItemRepository, InMemoryItemRepository>();
            containerRegistry.RegisterSingleton<ItemService>();

            // Inventory + Orders: 把 inventory 与 dispatcher 注入到仓储
          //  containerRegistry.RegisterSingleton<IInventoryService ,InMemoryInventoryService>();

            // 通过 mediator 构造 dispatcher（实现 IDomainEventDispatcher）
            containerRegistry.RegisterInstance<Domain.Abstractions.Events.IDomainEventDispatcher>(new InMemoryDomainEventDispatcher(mediator));

           // containerRegistry.RegisterSingleton<IOrderRepository, InMemoryOrderRepository>();

            // Application 层服务
            containerRegistry.RegisterSingleton<OrderService>();

            // ViewModel
            containerRegistry.Register<MainWindowViewModel>();

            containerRegistry.Register<MainWindow>();
        }
    }
}