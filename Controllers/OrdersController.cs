using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using abcretailapp.Models;
using abcretailapp.Services;

namespace abcretailapp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AzureQueueService _queue;
        private readonly AzureOrderService _orders;      
        private readonly AzureProductService _products;  
        private readonly AzureFileService _files;        

        public OrdersController(
            AzureQueueService queue,
            AzureOrderService orders,
            AzureProductService products,
            AzureFileService files)
        {
            _queue = queue;
            _orders = orders;
            _products = products;
            _files = files;
        }

        // Shows queue peek
        public IActionResult Index()
        {
            var messages = _queue.Peek(32).ToList();
            ViewBag.Count = messages.Count;
            return View(messages);
        }

        // Simple order form
        public IActionResult Create() => View(new OrderMessage());

        // Orders/Create
        [HttpPost]
        public async Task<IActionResult> Create(OrderMessage order)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(order.ProductName) || order.Quantity < 1)
            {
                TempData["Error"] = "Please choose a product and quantity.";
                return View(order);
            }

            // 1) Lookup product to get unit price
            var product = _products.List().FirstOrDefault(p => p.Name == order.ProductName);
            double unit = product?.Cost ?? 0d;     
            double total = unit * order.Quantity;

            //Persist to PlacedOrders table 
            await _orders.AddAsync(new PlacedOrderEntity
            {
                CustomerName = order.CustomerName ?? "Guest",
                ProductName = order.ProductName,
                Quantity = order.Quantity,
                UnitCost = unit,
                TotalCost = total,
                OrderedUtc = DateTime.UtcNow
            });

            //send queue message 
            await _queue.EnqueueAsync(order);

            // Log to Azure Files 
            await _files.AppendLogAsync($"Order placed: {order.CustomerName} -> {order.ProductName} x{order.Quantity} (total R {total:0.00})");

            TempData["Success"] = $"Order queued. Total: R {total:0.00}";
            return RedirectToAction(nameof(Index));
        }

        
        [HttpPost]
        public async Task<IActionResult> Seed()
        {
            var demo = new[]
            {
                new OrderMessage { CustomerName = "Nosipho Majola",    ProductName = "Sneakers",    Quantity = 1 },
                new OrderMessage { CustomerName = "Nkanyiso Dlamini",  ProductName = "Headphones",  Quantity = 2 },
                new OrderMessage { CustomerName = "Nqobile Matiwane",  ProductName = "Backpack",    Quantity = 1 },
                new OrderMessage { CustomerName = "Nomfundo Nzuza",    ProductName = "Jacket",      Quantity = 3 },
                new OrderMessage { CustomerName = "Mvelo Khumalo",     ProductName = "Smart Watch", Quantity = 1 },
            };

            foreach (var o in demo)
            {
                var product = _products.List().FirstOrDefault(p => p.Name == o.ProductName);
                double unit = product?.Cost ?? 0d;
                double total = unit * o.Quantity;

                await _orders.AddAsync(new PlacedOrderEntity
                {
                    CustomerName = o.CustomerName,
                    ProductName = o.ProductName,
                    Quantity = o.Quantity,
                    UnitCost = unit,
                    TotalCost = total,
                    OrderedUtc = DateTime.UtcNow
                });

                await _queue.EnqueueAsync(o);
                await _files.AppendLogAsync($"Order placed (seed): {o.CustomerName} -> {o.ProductName} x{o.Quantity} (total R {total:0.00})");
            }

            TempData["Success"] = "Seeded 5 orders.";
            return RedirectToAction(nameof(Index));
        }

      
        public IActionResult Placed()
        {
            var list = _orders.List().ToList();
            return View(list);
        }
    }
}
