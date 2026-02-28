using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureLeases
{
    internal class AzureLease
    {
        private static string _container_name = "rohitdata";
        private static string _connection_string = "Your connection string";
        private static string _blob_name = "doc.txt";

        public static void ModifyFile()
        {
            BlobServiceClient _service_client = new BlobServiceClient(_connection_string);

            BlobContainerClient _container_client = _service_client.GetBlobContainerClient(_container_name);

            BlobClient _blob_client = _container_client.GetBlobClient(_blob_name);

            MemoryStream _memory = new MemoryStream();

            _blob_client.DownloadTo(_memory);
            _memory.Position = 0;
            StreamReader _reader = new StreamReader(_memory);
            Console.WriteLine(_reader.ReadToEnd());

            BlobLeaseClient _blob_lease_client = _blob_client.GetBlobLeaseClient();
            BlobLease _lease = _blob_lease_client.Acquire(TimeSpan.FromSeconds(30));

            Console.WriteLine($"The lease is {_lease.LeaseId}");


            StreamWriter _writer = new StreamWriter(_memory);
            _writer.Write(" Now changed Again..!!");
            _writer.Flush();

            BlobUploadOptions _blobUploadOptions = new BlobUploadOptions()
            {
                Conditions = new BlobRequestConditions()
                {
                    LeaseId = _lease.LeaseId
                }
            };

            _memory.Position = 0;
            //_blob_client.Upload(_memory, true);
            _blob_client.Upload(_memory, _blobUploadOptions);
            _blob_lease_client.Release();

            Console.WriteLine("--Change made for the second time");
            Console.ReadKey();
        }
    }
}
