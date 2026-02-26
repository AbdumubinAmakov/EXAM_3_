using System;

namespace Domain;

public class Products
{
    public int id{get;set;}
    public string name{get;set;}=string.Empty;
    public string description{get;set;}=string.Empty;
     public decimal price{get;set;}
    public string categories{get;set;}=string.Empty;
    public int stockquantity{get;set;}
    public string manufacturer{get;set;}=string.Empty;
}
