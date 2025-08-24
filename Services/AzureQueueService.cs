using System.Text.Json;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using abcretailapp.Models;

namespace abcretailapp.Services
{
    public class AzureQueueService
    {
        private readonly QueueClient _queue;

        public AzureQueueService(QueueServiceClient queueServiceClient, string queueName)
        {
            _queue = queueServiceClient.GetQueueClient(queueName);
            _queue.CreateIfNotExists();
        }

        
        public async Task EnqueueRawAsync(object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            await _queue.SendMessageAsync(json); 
        }

        // Backward-compatible for OrderMessage
        public Task EnqueueAsync(OrderMessage msg) => EnqueueRawAsync(msg);

        public IEnumerable<string> Peek(int max = 32)
        {
            PeekedMessage[] messages = _queue.PeekMessages(max);
            foreach (var m in messages)
            {
                yield return m.MessageText ?? string.Empty; 
            }
        }

        public async Task<int> GetApproximateCountAsync()
        {
            var props = await _queue.GetPropertiesAsync();
            return props.Value.ApproximateMessagesCount;
        }
    }
}
