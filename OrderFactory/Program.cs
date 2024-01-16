using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderFactory.Orders.Enums;
using OrderFactory.Orders.Services.Factory;
using OrderFactory.Orders.Services.Interfaces;

var builder = Host.CreateApplicationBuilder(args);

// Register all implementations of IOrderService dynamically
var orderServiceTypes = typeof(IOrderService).Assembly
    .GetTypes()
    .Where(t => typeof(IOrderService).IsAssignableFrom(t)
             && t is { IsClass: true, IsAbstract: false });

foreach (var type in orderServiceTypes)
{
    builder.Services.AddTransient(typeof(IOrderService), type);
}

builder.Services.AddTransient<IOrderServiceFactory, OrderServiceFactory>();

using IHost host = builder.Build();

using IServiceScope serviceScope = host.Services.CreateScope();
IServiceProvider provider = serviceScope.ServiceProvider;

var factory = provider.GetService<IOrderServiceFactory>()!;

var histopathologyService = factory.Resolve(Departments.Histopathology);
var pathologyService = factory.Resolve(Departments.Pathology);

var histoMessage = histopathologyService.GenerateMessage("Histoservice hit");
var pathologyMessage = pathologyService.GenerateMessage("Pathoservice hit");

Console.WriteLine(histoMessage);
Console.WriteLine(pathologyMessage);
Console.ReadLine();

host.Run();

