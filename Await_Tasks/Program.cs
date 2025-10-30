//-----------------------------------------------------Task 1-----------------------------------------------------------
/*using System;
using System.Threading.Tasks;
//Fetch Data from Multiple Sources Concurrently
namespace ConcurrentDataFetch
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting concurrent data fetch...");

            // Step 1: Start all tasks concurrently
            Task<string> usersTask = GetUsersAsync();
            Task<string> ordersTask = GetOrdersAsync();
            Task<string> productsTask = GetProductsAsync();

            // Step 2: Wait for all tasks to complete
            await Task.WhenAll(usersTask, ordersTask, productsTask);

            // Step 3: Get the results
            string usersResult = usersTask.Result;
            string ordersResult = ordersTask.Result;
            string productsResult = productsTask.Result;

            // Step 4: Display results
            Console.WriteLine("\n--- All data fetched ---");
            Console.WriteLine(usersResult);
            Console.WriteLine(ordersResult);
            Console.WriteLine(productsResult);
        }

        // Simulate fetching users
        static async Task<string> GetUsersAsync()
        {
            Console.WriteLine("Fetching users...");
            await Task.Delay(2000); // simulate API delay
            return "Users data: [User1, User2, User3]";
        }

        // Simulate fetching orders
        static async Task<string> GetOrdersAsync()
        {
            Console.WriteLine("Fetching orders...");
            await Task.Delay(3000); // simulate API delay
            return "Orders data: [Order1, Order2, Order3]";
        }

        // Simulate fetching products
        static async Task<string> GetProductsAsync()
        {
            Console.WriteLine("Fetching products...");
            await Task.Delay(2500); // simulate API delay
            return "Products data: [Product1, Product2, Product3]";
        }
    }
}*/

//-----------------------------------------------------Task 2-----------------------------------------------------------
/*using System;
using System.IO;
using System.Threading.Tasks;
//Asynchronous File Read and Write
namespace AsyncFileReadWriteDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string inputFile = "input.txt";
            string outputFile = "output.txt";

            // Step 1: Ensure input file exists (for demo purposes)
            if (!File.Exists(inputFile))
            {
                await File.WriteAllTextAsync(inputFile, "Hello async world!");
                Console.WriteLine("Created sample input.txt");
            }

            Console.WriteLine("Reading file asynchronously...");

            // Step 2: Read file asynchronously
            string data = await File.ReadAllTextAsync(inputFile);

            Console.WriteLine($"Original Data: {data}");

            // Step 3: Process data (convert to uppercase)
            string processedData = data.ToUpper();

            // Step 4: Write the processed data asynchronously to a new file
            Console.WriteLine("Writing processed data to output.txt...");
            await File.WriteAllTextAsync(outputFile, processedData);

            Console.WriteLine("File write complete!");
            Console.WriteLine($"Processed content written to: {outputFile}");
        }
    }
}*/

//-----------------------------------------------------Task 3-----------------------------------------------------------
/*using System;
using System.Threading.Tasks;
//Perform Long-Running Operation Without Blocking UI
namespace LongRunningAsyncDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting long-running process...");

            // Step 1: Start the long-running process (async)
            Task processTask = ProcessDataAsync();

            // Step 2: Keep main thread responsive
            Console.WriteLine("You can still type while processing... (type 'exit' to stop)");

            string? input;
            do
            {
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && input.ToLower() != "exit")
                {
                    Console.WriteLine($"You typed: {input}");
                }
            } while (input?.ToLower() != "exit");

            // Step 3: Wait for the background task to finish before closing
            await processTask;

            Console.WriteLine("Processing complete. Program finished.");
        }

        static async Task ProcessDataAsync()
        {
            // Simulate a long-running operation (e.g., data processing)
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Processing item {i}...");
                await Task.Delay(1000); // simulate work (1 second per item)
            }
        }
    }
}*/

//-----------------------------------------------------Task 4-----------------------------------------------------------
/*using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Linq;
//Download Multiple URLs Concurrently
namespace ConcurrentUrlDownloader
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Step 1: Define the URLs
            var urls = new[]
            {
                "https://example.com",
                "https://dotnet.microsoft.com",
                "https://learn.microsoft.com",
                "https://www.wikipedia.org"
            };

            Console.WriteLine("Starting concurrent downloads...\n");

            // Step 2: Create HttpClient instance (best practice: reuse it)
            using HttpClient client = new HttpClient();

            // Step 3: Start all downloads concurrently
            var downloadTasks = urls.Select(url => DownloadAsync(client, url)).ToArray();

            // Step 4: Wait for all downloads to complete
            await Task.WhenAll(downloadTasks);

            Console.WriteLine("\n All downloads completed!");
        }

        // Step 5: Define the async method for downloading and showing results
        static async Task DownloadAsync(HttpClient client, string url)
        {
            try
            {
                Console.WriteLine($"Downloading: {url}");

                // Fetch page content asynchronously
                string content = await client.GetStringAsync(url);

                Console.WriteLine($" Completed: {url} (Length: {content.Length} characters)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error downloading {url}: {ex.Message}");
            }
        }
    }
}*/

//-----------------------------------------------------Task 5-----------------------------------------------------------
/*using System;
using System.IO;
using System.Numerics;  // For BigInteger
using System.Threading.Tasks;
//Run CPU-Bound and IO-Bound Tasks Together
namespace CpuAndIoAsyncDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting CPU-bound and I/O-bound tasks...\n");

            string filePath = "data.txt";

            // Step 1: Create sample file if it doesn't exist
            if (!File.Exists(filePath))
            {
                await File.WriteAllTextAsync(filePath, "This is sample data for I/O-bound task.");
                Console.WriteLine("Created sample data.txt file.\n");
            }

            // Step 2: Start both tasks concurrently
            Task<BigInteger> computeTask = Task.Run(() => CalculateFactorial(10000)); // CPU-bound
            Task<string> readTask = File.ReadAllTextAsync(filePath); // I/O-bound

            Console.WriteLine("Tasks started... Working in parallel!\n");

            // Step 3: Wait for both to finish
            await Task.WhenAll(computeTask, readTask);

            // Step 4: Get results
            BigInteger factorialResult = computeTask.Result;
            string fileData = readTask.Result;

            Console.WriteLine("Both tasks completed!\n");
            Console.WriteLine($"File content: {fileData}");
            Console.WriteLine($"Factorial(10000) has {factorialResult.ToString().Length} digits!");
        }

        // CPU-bound function (runs on background thread)
        static BigInteger CalculateFactorial(int n)
        {
            BigInteger result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}
*/