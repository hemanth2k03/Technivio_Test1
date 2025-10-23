using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

// Simple record for JSON test
public record Person(string Name, int Age);

class Program
{
    static async Task<int> Main(string[] args)
    {
        var sw = Stopwatch.StartNew();
        Console.WriteLine("=== C# Environment Smoke Test ===");

        // Runtime/OS info
        Console.WriteLine($"Framework : {RuntimeInformation.FrameworkDescription}");
        Console.WriteLine($"OS        : {RuntimeInformation.OSDescription}");
        Console.WriteLine($"Arch      : {RuntimeInformation.OSArchitecture}");
        Console.WriteLine($"CurrentDir: {Directory.GetCurrentDirectory()}");
        Console.WriteLine($"Args      : {(args.Length == 0 ? "(none)" : string.Join(" ", args))}");
        Console.WriteLine();

        // File I/O
        Console.WriteLine("[1/6] File I/O");
        string tmp = Path.Combine(Path.GetTempPath(), $"cs_smoke_{Guid.NewGuid():N}.txt");
        File.WriteAllText(tmp, "hello world");
        string readBack = File.ReadAllText(tmp);
        File.Delete(tmp);
        Console.WriteLine($"  Temp file roundtrip OK? {readBack == "hello world"}");
        Console.WriteLine();

        // LINQ and math
        Console.WriteLine("[2/6] LINQ");
        var nums = Enumerable.Range(1, 1000).ToArray();
        int sum = nums.Sum();
        double avg = nums.Average();
        var evens = nums.Where(n => n % 2 == 0).Take(5).ToArray();
        Console.WriteLine($"  Sum= {sum}, Avg= {avg:F2}, First 5 evens= {string.Join(",", evens)}");
        Console.WriteLine();

        // Parallelism
        Console.WriteLine("[3/6] Parallel sum");
        long parSum = nums.AsParallel().Sum(n => (long)n);
        Console.WriteLine($"  PLINQ sum= {parSum} (matches LINQ? {parSum == sum})");
        Console.WriteLine();

        // JSON serialize/deserialize
        Console.WriteLine("[4/6] JSON");
        var alice = new Person("Ada Lovelace", 37);
        string json = JsonSerializer.Serialize(alice);
        var alice2 = JsonSerializer.Deserialize<Person>(json);
        Console.WriteLine($"  JSON roundtrip OK? {alice2 == alice}");
        Console.WriteLine();

        // Exceptions
        Console.WriteLine("[5/6] Exceptions");
        try { _ = int.Parse("not-an-int"); }
        catch (FormatException) { Console.WriteLine("  Caught expected FormatException"); }
        Console.WriteLine();

        // Optional HTTP GET (skip with --no-net)
        Console.WriteLine("[6/6] HTTP (optional)");
        bool skipNet = args.Any(a => a.Equals("--no-net", StringComparison.OrdinalIgnoreCase));
        if (skipNet)
        {
            Console.WriteLine("  Skipped (flag --no-net)");
        }
        else
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                using var resp = await http.GetAsync("https://example.com");
                string body = await resp.Content.ReadAsStringAsync();
                Console.WriteLine($"  Status={(int)resp.StatusCode}, BodyLength={body.Length}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  HTTP failed: {ex.Message}");
            }
        }

        sw.Stop();
        Console.WriteLine();
        Console.WriteLine($"All checks completed in {sw.ElapsedMilliseconds} ms");
        return 0;
    }
}
