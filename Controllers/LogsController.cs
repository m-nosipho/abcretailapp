using Microsoft.AspNetCore.Mvc;
using abcretailapp.Services;

namespace abcretailapp.Controllers
{
    public class LogsController : Controller
    {
        private readonly AzureFileService _files;
        public LogsController(AzureFileService files) => _files = files;

        public IActionResult Index()
        {
            var files = _files.ListFiles().ToList();
            return View(files);
        }

        [HttpPost]
        public async Task<IActionResult> Seed()
        {
            for (int i = 1; i <= 5; i++)
                await _files.AppendLogAsync($"Seed log line {i} at {DateTime.UtcNow:o}");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Write(string message)
        {
            await _files.AppendLogAsync(string.IsNullOrWhiteSpace(message) ? "Manual log entry" : message);
            return RedirectToAction(nameof(Index));
        }
    }
}
