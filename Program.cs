using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== SECURED MULTI-API FETCHER ===\n");

        var stopwatch = Stopwatch.StartNew();

        // 🔐 Step 1: Get Token
        string token = await GetToken();
        Console.WriteLine("Token Received!\n");

        // ✅ Correct URLs (your port 7175)
        var apiUrls = new List<string>
        {
            "https://localhost:7175/api/data/1",
            "https://localhost:7175/api/data/2",
            "https://localhost:7175/api/data/3",
            "https://localhost:7175/api/data/4",
            "https://localhost:7175/api/data/5"
        };

        var tasks = new List<Task<ApiResult>>();

        // 🔥 Parallel API Calls
        foreach (var url in apiUrls)
        {
            tasks.Add(CallApiAsync(url, token));
        }

        // Wait for all
        var results = await Task.WhenAll(tasks);

        stopwatch.Stop();

        Console.WriteLine("\n=== RESULTS ===\n");

        foreach (var result in results)
        {
            Console.WriteLine($"URL: {result.Url}");
            Console.WriteLine($"Title: {result.Title}");
            Console.WriteLine($"Length: {result.Length}");
            Console.WriteLine("---------------------------");
        }

        Console.WriteLine($"\nExecution Time: {stopwatch.Elapsed.TotalSeconds} seconds");
    }

    // 🔐 LOGIN → GET TOKEN
    static async Task<string> GetToken()
    {
        var handler = new HttpClientHandler()
        {
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        };

        using var client = new HttpClient(handler);

        var response = await client.PostAsync("https://localhost:7175/api/auth/login", null);

        var json = await response.Content.ReadAsStringAsync();

        var doc = JsonDocument.Parse(json);

        return doc.RootElement.GetProperty("token").GetString();
    }

    // 🔥 CALL API WITH TOKEN
    static async Task<ApiResult> CallApiAsync(string url, string token)
    {
        var handler = new HttpClientHandler()
        {
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        };

        using var client = new HttpClient(handler);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var startTime = DateTime.Now;
        Console.WriteLine($"Calling: {url} at {startTime:HH:mm:ss}");

        var response = await client.GetStringAsync(url);

        var endTime = DateTime.Now;
        Console.WriteLine($"Completed: {url} at {endTime:HH:mm:ss}");

        var json = JsonDocument.Parse(response);

        return new ApiResult
        {
            Url = url,
            Title = json.RootElement.GetProperty("title").GetString(),
            Length = response.Length
        };
    }
}

// Model
class ApiResult
{
    public string Url { get; set; }
    public string Title { get; set; }
    public int Length { get; set; }
}