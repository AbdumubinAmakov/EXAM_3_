using System;
using Domain;
using Infrastructure.Interfaces;
using Npgsql;


namespace Infrastructure.Services;

public class CustomerService : ICustomerService
{
    string connectionString = @"Host=localhost;
                            Port=5432;
                            Username=postgres;
                            Database=E-Comerce;
                            Password=12345";

    public List<Customers> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        var result = new List<Customers>();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"select * from customers where date(registration_date) between date(@startDate) and date(@endDate)";

        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("startDate", startDate).ToString();
        command.Parameters.AddWithValue("endDate", endDate).ToString();

        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var customer = new Customers
            {
                id = reader.GetInt32(0),
                firstname=reader.GetString(1),
                lastname=reader.GetString(2),
                email=reader.GetString(3),
                phone=reader.GetString(4),
                address=reader.GetString(5),
                registrationdate=reader.GetDateTime(6)
            };
            result.Add(customer);
        }
        return result;
    }
}
