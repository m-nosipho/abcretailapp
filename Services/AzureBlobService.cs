using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace abcretailapp.Services
{
    public class AzureBlobService
    {
        private readonly BlobContainerClient _container;

        public AzureBlobService(BlobServiceClient bsc, string containerName)
        {
            _container = bsc.GetBlobContainerClient(containerName);
            _container.CreateIfNotExists();
            _container.SetAccessPolicy(PublicAccessType.Blob);
        }

        public async Task<string> UploadAsync(string fileName, Stream content)
        {
            var blob = _container.GetBlobClient(fileName);
            await blob.UploadAsync(content, overwrite: true);
            return blob.Uri.ToString(); 
        }
        public IEnumerable<(string Name, Uri Uri)> List()
        {
            foreach (var item in _container.GetBlobs())
            {
                var client = _container.GetBlobClient(item.Name);
                yield return (item.Name, client.Uri);
            }
        }

        public async Task DeleteAsync(string name) =>
            await _container.DeleteBlobIfExistsAsync(name);
    }
}
