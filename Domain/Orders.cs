using System;

namespace Domain;

public class Orders
{
     public int id{get;set;}
     public int customerid{get;set;}
     public int productid{get;set;}
     public DateTime orderdate{get;set;}
     public int quantity{get;set;}
     public decimal totalprice{get;set;}
    public string status{get;set;}=string.Empty;
}
