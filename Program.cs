using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BlobQuickstartV12
{
    class Program
    {
        static async Task Main()
        {
            Console.WriteLine("Azure Blob storage v12 - .NET quickstart sample\n");
            string connectionString = Environment.GetEnvironmentVariable("netflixkey");

            if (string.IsNullOrEmpty(connectionString))
            {
                System.Console.WriteLine("connectionString is empty.");
                return;
            }
            // Create a BlobServiceClient object which will be used to create a container client
                BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);

            //Create a unique name for the container
            string containerName = "quickstartblobs";

            // Create the container and return a container client object
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Get a container client
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

            // Create a local file in the ./data/ directory for uploading and downloading
            string localPath = "./data/";
            Directory.CreateDirectory(localPath);
            string fileName = "quickstart_" + Guid.NewGuid().ToString() + ".txt";
            string localFilePath = Path.Combine(localPath, fileName);

            // Write text to the file
            await File.WriteAllTextAsync(localFilePath, "Hello, World! From Anjum");

            // Get a reference to a blob
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            Console.WriteLine("Uploading to Blob storage as blob:\n\t {0}\n", blobClient.Uri);

            // Open the file and upload its data
            using FileStream uploadFileStream = File.OpenRead(localFilePath);
            await blobClient.UploadAsync(uploadFileStream,overwrite: true);
            uploadFileStream.Close();
            
System.Console.WriteLine("List Blob Containers");
            //List Blob in container
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
            {
                Console.WriteLine($"Upload Complete: {blobItem.Name}");
            }
    }

        }
             
}
