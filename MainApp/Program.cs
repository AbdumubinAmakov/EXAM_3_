using Infrastructure.Services;

// var order=new OrderService();
// var order1=order.GetOrderCountByCustomer();
// foreach (var item in order1)
// {
//     Console.WriteLine($"{item.firstname}, {item.count}");
// }

// var product=new ProductService();
// var product1=product.GetProductsByCategory("Category C");
// foreach (var item in product1)
// {
//     Console.WriteLine($"{item.id}, {item.name}, {item.description}, {item.price}, {item.categories}, {item.stockquantity}, {item.manufacturer}");
// }

// var product=new ProductService();
// var product1=product.GetUniqueManufacturers();
// foreach (var item in product1)
// {
//     Console.WriteLine($"{item.id}, {item.name}, {item.description}, {item.price}, {item.categories}, {item.stockquantity}, {item.manufacturer}");
// }

// var customer=new CustomerService();
// DateTime startDate=DateTime.Parse("2024-01-09");
// DateTime endDate=DateTime.Parse("2024-03-11");
// var customer1=customer.GetCustomersRegisteredBetween(startDate, endDate);
// foreach (var item in customer1)
// {
//     Console.WriteLine($"{item.id}, {item.firstname}, {item.lastname}, {item.email}, {item.phone}, {item.address}, {item.registrationdate}");
// }

var order=new OrderService();
var order1=order.GetCustomerWithMaxOrders();
if (order1!=null){
Console.WriteLine($"{order1.id}, {order1.firstname}, {order1.lastname}, {order1.email}, {order1.phone}, {order1.address}, {order1.registrationdate}");
}
else Console.WriteLine("Hej kas kharid nakardaas.");