using System;
using Domain;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    public  List<Products> GetProductsByCategory(string category);
    public List<Products> GetUniqueManufacturers();
}
