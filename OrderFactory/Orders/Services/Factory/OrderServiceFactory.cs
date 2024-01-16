using OrderFactory.Orders.Enums;
using OrderFactory.Orders.Services.Interfaces;

namespace OrderFactory.Orders.Services.Factory;

public sealed class OrderServiceFactory(IEnumerable<IOrderService> orderServices) : IOrderServiceFactory
{
    public IOrderService Resolve(Departments department)
    {
        return orderServiceDictionary.TryGetValue(department, out var service)
            ? service
            : throw new NotSupportedException($"Department '{department}' is not supported.");
    }

    private readonly Dictionary<Departments, IOrderService> orderServiceDictionary =
        orderServices.ToDictionary(s => s.Department);
}
