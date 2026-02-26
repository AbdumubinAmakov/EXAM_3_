using System;

namespace Domain;

public class Customers
{
    public int id{get;set;}
    public string firstname{get;set;}=string.Empty;
    public string lastname{get;set;}=string.Empty;
    public string email{get;set;}=string.Empty;
    public string phone{get;set;}=string.Empty;
    public string address{get;set;}=string.Empty;
    public DateTime registrationdate{get;set;}
}
