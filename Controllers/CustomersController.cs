using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using abcretailapp.Models;
using abcretailapp.Services;

namespace abcretailapp.Controllers
{
    public class CustomersController : Controller
    {
        private readonly AzureCustomerService _customers;
        private readonly AzureFileService _files; 

        public CustomersController(AzureCustomerService customers, AzureFileService files)
        {
            _customers = customers;
            _files = files;
        }

        // Customers
        public IActionResult Index()
        {
            var list = _customers.List().ToList();
            return View(list);
        }

        // Customers/Create
        public IActionResult Create() => View(new CustomerEntity());

        //Customers/Create
        [HttpPost]
        public async Task<IActionResult> Create(CustomerEntity model)
        {
            if (!ModelState.IsValid) return View(model);

            await _customers.AddAsync(model);
            await _files.AppendLogAsync($"Customer created: {model.Name} ({model.Email})");

            TempData["Success"] = "Customer created.";
            return RedirectToAction(nameof(Index));
        }

        // Customers/Edit
        public async Task<IActionResult> Edit(string id)
        {
            var c = await _customers.GetAsync(id);
            if (c is null) return NotFound();
            return View(c);
        }

        // Customers/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(string id, CustomerEntity model)
        {
            if (id != model.RowKey) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            await _customers.UpdateAsync(model);
            await _files.AppendLogAsync($"Customer updated: {model.Name} ({model.RowKey})");

            TempData["Success"] = "Customer updated.";
            return RedirectToAction(nameof(Index));
        }

        // Customers/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await _customers.DeleteAsync(id);
            await _files.AppendLogAsync($"Customer deleted: {id}");

            TempData["Success"] = "Customer deleted.";
            return RedirectToAction(nameof(Index));
        }

     

           
        }
    }

