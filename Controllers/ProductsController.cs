using Microsoft.AspNetCore.Mvc;
using abcretailapp.Services;
using abcretailapp.Models;

namespace abcretailapp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AzureProductService _products;
        private readonly AzureQueueService _queue;
        private readonly AzureFileService _files;
        private readonly AzureBlobService _media;

        public ProductsController(
            AzureProductService products,
            AzureQueueService queue,
            AzureFileService files,
            AzureBlobService media)
        {
            _products = products;
            _queue = queue;
            _files = files;
            _media = media;
        }

        public IActionResult Index()
        {
            var list = _products.List().ToList();
            return View(list);
        }

        public IActionResult Create() => View(new ProductEntity());

        [HttpPost]
        public async Task<IActionResult> Create(ProductEntity model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            // If user selected a file, upload it to blob storage and set ImageUrl
            if (imageFile is not null && imageFile.Length > 0)
            {
                var safeName = $"{Guid.NewGuid():N}{Path.GetExtension(imageFile.FileName)}";
                await using var s = imageFile.OpenReadStream();
                model.ImageUrl = await _media.UploadAsync(safeName, s);
            }

            await _products.AddAsync(model);

            // Queue  JSON
            await _queue.EnqueueRawAsync(new
            {
                Event = "ProductAdded",
                ProductId = model.RowKey,
                Name = model.Name,
                Cost = model.Cost,
                Quantity = model.Quantity,
                AddedUtc = DateTime.UtcNow.ToString("o")
            });
            await _files.AppendLogAsync($"Product added: {model.Name} (qty {model.Quantity}, cost {model.Cost})");

            // Low stock alert 
            if (model.Quantity < 5)
            {
                await _queue.EnqueueRawAsync(new
                {
                    Event = "LowStock",
                    ProductId = model.RowKey,
                    Name = model.Name,
                    Quantity = model.Quantity,
                    Note = "Below threshold 5 – restock",
                    AtUtc = DateTime.UtcNow.ToString("o")
                });
                await _files.AppendLogAsync($"LOW STOCK: {model.Name} qty {model.Quantity}");
                TempData["Warning"] = $"{model.Name} is low on stock (qty {model.Quantity}).";
            }
            else
            {
                TempData["Success"] = "Product created.";
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return RedirectToAction(nameof(Index));
            var p = _products.Get(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, ProductEntity model, IFormFile? imageFile)
        {
            if (id != model.RowKey) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            // If a new file was uploaded, replace image
            if (imageFile is not null && imageFile.Length > 0)
            {
                var safeName = $"{Guid.NewGuid():N}{Path.GetExtension(imageFile.FileName)}";
                await using var s = imageFile.OpenReadStream();
                model.ImageUrl = await _media.UploadAsync(safeName, s);
            }

            await _products.UpdateAsync(model);
            TempData["Success"] = "Product updated.";

            if (model.Quantity < 5)
            {
                await _queue.EnqueueRawAsync(new
                {
                    Event = "LowStock",
                    ProductId = model.RowKey,
                    Name = model.Name,
                    Quantity = model.Quantity,
                    Note = "Below threshold 5 – restock",
                    AtUtc = DateTime.UtcNow.ToString("o")
                });
                await _files.AppendLogAsync($"LOW STOCK (after edit): {model.Name} qty {model.Quantity}");
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var p = _products.Get(id);
            if (p != null)
            {
                await _products.DeleteAsync(id);
                await _queue.EnqueueRawAsync(new
                {
                    Event = "ProductDeleted",
                    ProductId = id,
                    Name = p.Name,
                    DeletedUtc = DateTime.UtcNow.ToString("o")
                });
                await _files.AppendLogAsync($"Product deleted: {p.Name}");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
