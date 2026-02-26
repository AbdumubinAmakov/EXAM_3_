using System;
using Domain;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    public List<Customers> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate);
    
}
