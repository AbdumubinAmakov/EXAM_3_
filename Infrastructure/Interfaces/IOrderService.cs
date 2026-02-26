using System;
namespace Infrastructure.Interfaces;
using Domain;
public interface IOrderService
{
    List<(string firstname, int count)> GetOrderCountByCustomer();
    Customers? GetCustomerWithMaxOrders();
    List<Orders> GetOrdersAboveAverageTotalPrice();
    List<Orders> GetOrdersByCustomer(int customerId);
    List<Orders> GetNewOrdersSortedByDate();
    List<Orders> GetTotalOrderValueByCustomer();
    List<Orders> GetProductOrderStatistics();
}
