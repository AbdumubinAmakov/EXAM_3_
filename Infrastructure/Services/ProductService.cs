using System;
using Domain;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class ProductService : IProductService
{
    string connectionString = @"Host=localhost;
                            Port=5432;
                            Username=postgres;
                            Database=E-Comerce;
                            Password=12345";

    public List<Products> GetProductsByCategory(string category)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"SELECT *
                    FROM products
                    where category=@category";

        using var command = new NpgsqlCommand(cmd, connection);
        command.Parameters.AddWithValue("category", category);
        var reader = command.ExecuteReader();
        var result = new List<Products>();

        while (reader.Read())
        {
            var product = new Products
            {
                id = reader.GetInt32(0),
                name = reader.GetString(1),
                description = reader.GetString(2),
                price = reader.GetDecimal(3),
                categories = reader.GetString(4),
                stockquantity = reader.GetInt32(5),
                manufacturer = reader.GetString(6)
            };
            result.Add(product);
        }


        return result;
    }

    public List<Products> GetUniqueManufacturers()
    {
        var result = new List<Products>();

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"select distinct on (manufacturer)* 
                        from products
                        order by manufacturer, id";

        using var command = new NpgsqlCommand(cmd, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var product = new Products
            {
                id = reader.GetInt32(0),
                name = reader.GetString(1),
                description = reader.GetString(2),
                price = reader.GetDecimal(3),
                categories = reader.GetString(4),
                stockquantity = reader.GetInt32(5),
                manufacturer = reader.GetString(6)
            };
            result.Add(product);
        }
        return result;
    }
}
