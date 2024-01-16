using OrderFactory.Orders.Enums;
using OrderFactory.Orders.Services.Interfaces;

namespace OrderFactory.Orders.Services.Factory;

internal interface IOrderServiceFactory
{
    IOrderService Resolve(Departments department);
}
