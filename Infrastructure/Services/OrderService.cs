using System;
using Domain;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    string connectionString = @"Host=localhost;
                            Port=5432;
                            Username=postgres;
                            Database=E-Comerce;
                            Password=12345";

    public Customers? GetCustomerWithMaxOrders()
{
    using var connection = new NpgsqlConnection(connectionString);
    connection.Open();

    var cmd = @"SELECT c.id, c.first_name, c.last_name, c.email, c.phone, c.address, c.registration_date
                FROM customers c
                LEFT JOIN orders o ON o.customer_id = c.id
                GROUP BY c.id, c.first_name, c.last_name, c.email, c.phone, c.address, c.registration_date
                ORDER BY COUNT(o.id) DESC
                LIMIT 1;";

    using var command = new NpgsqlCommand(cmd, connection);

    using var reader = command.ExecuteReader();

    if (reader.Read())
    {
        return new Customers
        {
            id = reader.GetInt32(0),
            firstname = reader.GetString(1),
            lastname = reader.GetString(2),
            email = reader.GetString(3),
            phone = reader.GetString(4),
            address = reader.GetString(5),
            registrationdate = reader.GetDateTime(6)
        };
    }

    return null;
}


    public List<Orders> GetNewOrdersSortedByDate()
    {
        throw new NotImplementedException();
    }

    public List<(string firstname, int count)> GetOrderCountByCustomer()
    {
        var result = new List<(string firstname, int count)>();

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT c.first_name, COUNT(*) AS count
                    FROM orders o
                    LEFT JOIN customers c ON o.customer_id = c.id
                    GROUP BY c.first_name;";

        using var command = new NpgsqlCommand(cmd, connection);
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string firstname = reader.GetString(0);
            int count = reader.GetInt32(1);
            result.Add((firstname, count));
        }

        return result;
    }

    public List<Orders> GetOrdersAboveAverageTotalPrice()
    {
        throw new NotImplementedException();
    }

    public List<Orders> GetOrdersByCustomer(int customerId)
    {
        throw new NotImplementedException();
    }

    public List<Orders> GetProductOrderStatistics()
    {
        throw new NotImplementedException();
    }

    public List<Orders> GetTotalOrderValueByCustomer()
    {
        throw new NotImplementedException();
    }
}
