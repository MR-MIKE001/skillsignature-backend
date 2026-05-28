using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using skillSignature.Domain.Interfaces.Services;

namespace skillSignature.Infrastructure.Services;

public class BlobService : IBlobService
{
    private readonly BlobServiceClient _client;
    private readonly string _container;

    public BlobService(IConfiguration config)
    {
        var connStr = config["Azure:BlobConnectionString"]
                         ?? throw new InvalidOperationException("Azure:BlobConnectionString missing");
        _container = config["Azure:BlobContainer"] ?? "profile";
        _client = new BlobServiceClient(connStr);
    }

    public async Task<string> UploadAsync(Stream stream, string blobName, string contentType)
    {
        var container = _client.GetBlobContainerClient(_container);
        await container.CreateIfNotExistsAsync(PublicAccessType.Blob);

        var blob = container.GetBlobClient(blobName);
        var opts = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
        };
        await blob.UploadAsync(stream, opts);
        return blob.Uri.ToString();
    }

    public async Task DeleteAsync(string blobUrl)
    {
        var uri = new Uri(blobUrl);
        var blobName = uri.AbsolutePath.TrimStart('/').Replace($"{_container}/", "");
        var container = _client.GetBlobContainerClient(_container);
        var blob = container.GetBlobClient(blobName);
        await blob.DeleteIfExistsAsync();
    }
}
