using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using abcretailapp.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// === Config ===
var config = builder.Configuration;
var storageConn = config.GetConnectionString("Storage") ?? string.Empty;

// (Optional; you can keep these if you read them elsewhere)
var tableName = config["StorageNames:Table"] ?? "Customers";
var containerName = config["StorageNames:BlobContainer"] ?? "product-media";
var queueName = config["StorageNames:Queue"] ?? "orders";
var fileShareName = config["StorageNames:FileShare"] ?? "logs";

// === Azure SDK clients (register ONCE) ===
builder.Services.AddSingleton(new TableServiceClient(storageConn));
builder.Services.AddSingleton(new BlobServiceClient(storageConn));
builder.Services.AddSingleton(new QueueServiceClient(storageConn));
builder.Services.AddSingleton(new ShareServiceClient(storageConn));

// === App services (register each ONCE) ===
// If you still actively use AzureTableService somewhere, keep this; else remove it.
builder.Services.AddSingleton(provider =>
    new AzureTableService(
        provider.GetRequiredService<TableServiceClient>(),
        tableName
    ));

// Storage-backed services used by controllers
builder.Services.AddSingleton(provider =>
    new AzureCustomerService(
        provider.GetRequiredService<TableServiceClient>(),
        "Customers"
    ));

builder.Services.AddSingleton(provider =>
    new AzureProductService(
        provider.GetRequiredService<TableServiceClient>(),
        "Products"
    ));

builder.Services.AddSingleton(provider =>
    new AzureOrderService(
        provider.GetRequiredService<TableServiceClient>(),
        "PlacedOrders"
    ));

builder.Services.AddSingleton(provider =>
    new AzureQueueService(
        provider.GetRequiredService<QueueServiceClient>(),
        queueName // "orders"
    ));

builder.Services.AddSingleton(provider =>
    new AzureFileService(
        provider.GetRequiredService<ShareServiceClient>(),
        fileShareName // "logs"
    ));

builder.Services.AddSingleton(provider =>
    new AzureBlobService(
        provider.GetRequiredService<BlobServiceClient>(),
        containerName // "product-media"
    ));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
