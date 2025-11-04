using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        // Step 1: List of working URLs
        List<string> urls = new List<string>
        {
            // PDF Files
            "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
            "https://www.africau.edu/images/default/sample.pdf",

            // Text Files
            "https://www.learningcontainer.com/wp-content/uploads/2020/04/sample-text-file.txt",

            // JSON Files / APIs
            "https://jsonplaceholder.typicode.com/todos/1",
            "https://jsonplaceholder.typicode.com/posts/1",
            "https://api.github.com/users/octocat",
            "https://www.learningcontainer.com/wp-content/uploads/2020/04/sample-text-file.txt", "https://jsonplaceholder.typicode.com/todos/1"
        };

        Console.WriteLine("Starting concurrent downloads...\n");

        Stopwatch sw = Stopwatch.StartNew();

        // Step 2: Start tasks for each download
        List<Task> downloadTasks = new List<Task>();
        int fileIndex = 1;

        foreach (string url in urls)
        {
            string fileName = $"File{fileIndex++}{GetExtension(url)}";
            downloadTasks.Add(DownloadFileAsync(url, fileName));
        }

        // Step 3: Wait for all downloads to complete
        await Task.WhenAll(downloadTasks);

        sw.Stop();
        Console.WriteLine($"\n All downloads completed in {sw.ElapsedMilliseconds} ms");
    }

    // Helper: Download a file asynchronously
    static async Task DownloadFileAsync(string url, string fileName)
    {
        try
        {
            using HttpClient client = new HttpClient();
            byte[] data = await client.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(fileName, data);
            Console.WriteLine($"Downloaded: {fileName} ({data.Length} bytes)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Failed to download {url}: {ex.Message}");
        }
    }

    // Helper: Get file extension based on URL or content
    static string GetExtension(string url)
    {
        if (url.EndsWith(".pdf")) return ".pdf";
        if (url.EndsWith(".txt")) return ".txt";
        if (url.EndsWith(".json")) return ".json";
        return ".json"; // default for APIs or unknown URLs
    }
}
