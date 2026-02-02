// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp3
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public List<Order> Orders { get; set; }
    }


    class Program
    {
        static void Main(string[] args)
        {

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, Amount = 1200, OrderDate = DateTime.Now.AddDays(-10) },
                new Order { OrderId = 2, CustomerId = 1, Amount = 800, OrderDate = DateTime.Now.AddDays(-40) },
                new Order { OrderId = 3, CustomerId = 2, Amount = 3000, OrderDate = DateTime.Now.AddDays(-5) },
                new Order { OrderId = 4, CustomerId = 3, Amount = 500, OrderDate = DateTime.Now.AddDays(-20) },
                new Order { OrderId = 5, CustomerId = 2, Amount = 1500, OrderDate = DateTime.Now.AddDays(-15) }
            };

            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    Name = "Meet",
                    Orders = orders.Where(o => o.CustomerId == 1).ToList()
                },
                new Customer
                {
                    CustomerId = 2,
                    Name = "Raj",
                    Orders = orders.Where(o => o.CustomerId == 2).ToList()
                },
                new Customer
                {
                    CustomerId = 3,
                    Name = "Dev",
                    Orders = orders.Where(o => o.CustomerId == 3).ToList()
                }
            };

            Console.WriteLine();


            Console.WriteLine("---> Calculate total order amount per customer using GroupBy ");
            var totalPerCustomer = orders
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    TotalAmount = g.Sum(x => x.Amount)
                });

            foreach (var item in totalPerCustomer)
            {
                Console.WriteLine($"Customer {item.CustomerId}, Total = {item.TotalAmount}");
            }
            Console.WriteLine();

            
            Console.WriteLine("---> Find top 3 customers by total spend ");
            var topCustomers = orders
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    TotalAmount = g.Sum(o => o.Amount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .Take(3);

            foreach (var item in topCustomers)
            {
                Console.WriteLine($"Top Customer {item.CustomerId}, Spend = {item.TotalAmount}");
            }

            Console.WriteLine();


            Console.WriteLine("---> Fetch orders from last 30 days using Where");
            var recentOrders = orders
                .Where(o => o.OrderDate >= DateTime.Now.AddDays(-30));

            foreach (var order in recentOrders)
            {
                Console.WriteLine($"Order {order.OrderId}, Date = {order.OrderDate:d}");
            }

            Console.WriteLine();


            // 4. Group orders by month
            Console.WriteLine("---> Group orders by month");

            var ordersByMonth = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    OrderCount = g.Count(),
                    TotalAmount = g.Sum(o => o.Amount)
                });

            foreach (var item in ordersByMonth)
            {
                Console.WriteLine($"{item.Month}/{item.Year} - Orders: {item.OrderCount}, Total: {item.TotalAmount}");
            }

            Console.WriteLine();


            // 5. Filter customers with average order value greater than 1000
            Console.WriteLine("---> Filter customers with average order value greater than 1000");

            var highValueCustomers = orders
                .GroupBy(o => o.CustomerId)
                .Where(g => g.Average(o => o.Amount) > 1000)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    AverageOrderValue = g.Average(o => o.Amount)
                });

            foreach (var customer in highValueCustomers)
            {
                Console.WriteLine($"Customer {customer.CustomerId}, Avg Order Value = {customer.AverageOrderValue}");
            }

            Console.WriteLine();
            

            // ------------------------------------------------------------------------------------------------


            // 6. Use Select to project customer summaries
            Console.WriteLine("---> Use Select to project customer summaries");

            var customerSummaries = customers
                .Select(c => new
                {
                    c.Name,
                    OrderCount = c.Orders.Count,
                    TotalAmount = c.Orders.Sum(o => o.Amount)
                });

            foreach (var summary in customerSummaries)
            {
                Console.WriteLine($"{summary.Name}: Orders = {summary.OrderCount}, Total = {summary.TotalAmount}");
            }

            Console.WriteLine();


            // 7. Use SelectMany to flatten all orders across customers
            Console.WriteLine("---> Use SelectMany to flatten all orders across customers");

            var allOrders = customers
                .SelectMany(c => c.Orders);

            foreach (var order in allOrders)
            {
                Console.WriteLine($"Order {order.OrderId}, Customer {order.CustomerId}, Amount = {order.Amount}");
            }

            Console.WriteLine();


            // 8. Calculate total order count and total amount
            Console.WriteLine("---> Calculate total order count and total amount");

            var totalOrderCount = customers
                .SelectMany(c => c.Orders)
                .Count();

            var totalOrderAmount = customers
                .SelectMany(c => c.Orders)
                .Sum(o => o.Amount);

            Console.WriteLine($"Total Orders = {totalOrderCount}");
            Console.WriteLine($"Total Amount = {totalOrderAmount}");


        }
    }
}