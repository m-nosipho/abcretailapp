using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure; 
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;

namespace abcretailapp.Services
{
    public class AzureFileService
    {
        private readonly ShareClient _share;

        public AzureFileService(ShareServiceClient shareServiceClient, string shareName)
        {
            _share = shareServiceClient.GetShareClient(shareName);
            _share.CreateIfNotExists(); 
        }

        private ShareDirectoryClient GetLogsDir()
        {
            var root = _share.GetRootDirectoryClient();
            var dir = root.GetSubdirectoryClient("system-logs");
            dir.CreateIfNotExists(); // ensure the folder exists
            return dir;
        }

        public async Task WriteLogEntryAsync(string message)
        {
            var dir = GetLogsDir();
            var fileName = $"log-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}.txt";
            var file = dir.GetFileClient(fileName);

            var bytes = Encoding.UTF8.GetBytes((message ?? "Log") + Environment.NewLine);
            var length = bytes.Length;

            // Create file exactly the size we need
            await file.CreateAsync(maxSize: length);

            using var ms = new MemoryStream(bytes);
            await file.UploadRangeAsync(new HttpRange(0, length), ms);
        }

        public Task AppendLogAsync(string message) => WriteLogEntryAsync(message);

        public IEnumerable<string> ListFiles()
        {
            var dir = GetLogsDir();
            return dir.GetFilesAndDirectories()
                      .Where(f => f.IsDirectory is not true) // true => directory; false/null => file
                      .Select(f => f.Name);
        }
    }
}
