using System;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata;
using System.Net.Http.Json;


namespace FiixMetrics;


class Program
{
    static async Task Main(string[] args)
    {
        // Console.WriteLine("Hello, Fiix V5 API Test!");
        string? tenant = Environment.GetEnvironmentVariable("FIIX_TENANT");
        string? apiKey = Environment.GetEnvironmentVariable("FIIX_API_KEY");
        string? accessKey = Environment.GetEnvironmentVariable("FIIX_ACCESS_KEY");
        string? secretKey = Environment.GetEnvironmentVariable("FIIX_SECRET_KEY");

        if (tenant == null || apiKey == null || accessKey == null || secretKey == null)
        {
            // Console.Write
            Console.WriteLine("Fiix variables not available from command line.");
            System.Environment.Exit(-1);
        }

        // Generate the auth signature
        string myAuthSignature = FiixApiUtils.GenerateAuthSignature(tenant, apiKey, accessKey, secretKey);

        // int myAssetId = 76563656;
        // int myUomId = 850660;
        // DateTimeOffset myDto = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
        // long myUnixTimestamp = myDto.ToUnixTimeMilliseconds();


        // Set up the request
        // MeterReading myNewMeterReading = new MeterReading
        // {
        //     MeterReadingUnitsID = myUomId,
        //     MeterReadingValue = 78,
        //     AssetID = myAssetId,
        //     DateSubmitted = myUnixTimestamp,
        //     ClassName = "MeterReading"
        // };

        // // 
        // AddRequest myNewAddRequest = new AddRequest
        // {
        //     ClassName = "MeterReading",
        //     Fields = "*",
        //     NewObject = myNewMeterReading,
        // };



        // Find an Asset with a Filter
        QlFilter myQlFilter = new QlFilter
        {
            Ql = "bolIsSite = ?",
            Parameters = [0]
        };
        List<dynamic> myFilters = new List<dynamic>();

        myFilters.Add(myQlFilter);

        FindRequest myFindRequest = new FindRequest
        {
            ClassName = "Asset",
            Fields = "*"
            // Filters = myFilters
        };

        // Create a new HTTP Client
        HttpClient myFiixClient = new HttpClient();
        string myNewRequestContent = JsonSerializer.Serialize(myFindRequest);

        StringContent requestContent = new StringContent(
            myNewRequestContent,
            Encoding.UTF8,
            "text/plain"
        );

        Console.WriteLine(myNewRequestContent);

        HttpRequestMessage myNewMessage = new()
        {
            Content = requestContent,
            Method = HttpMethod.Post,
            RequestUri = new Uri($"https://{tenant}.macmms.com/api/?service=cmms&appKey={apiKey}&accessKey={accessKey}&signatureMethod=HmacSHA256&signatureVersion=1")
        };
        myNewMessage.Headers.Add("Authorization", myAuthSignature);

        HttpResponseMessage myResponse = await myFiixClient.SendAsync(myNewMessage);
        myResponse.EnsureSuccessStatusCode();
        string jsonResponse = await myResponse.Content.ReadAsStringAsync();
        FindResponse? myFindResponse = await myResponse.Content.ReadFromJsonAsync<FindResponse>();

        Console.WriteLine(jsonResponse);
        Console.WriteLine(myFindResponse?.ResponseType);
        
        Console.WriteLine(myFindResponse?.Objects?[0].GetProperty("strName"));
        
        foreach (var newAsset in myFindResponse?.Objects)
        {

            try
            {
                Console.WriteLine(newAsset.GetProperty("strName"));
                Console.WriteLine(newAsset.GetProperty("strDescription"));
                Console.WriteLine("\n");
            }

            catch (System.Collections.Generic.KeyNotFoundException)
            {
                Console.WriteLine("There was an asset with the key not found.");
                Console.WriteLine("\n");
                continue;
            }
        }

        Console.WriteLine($"Total assets: {myFindResponse?.TotalObjects}");
    }
}
