using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure;
using UTM_Market.Application;
using UTM_Market.Core.UseCases;
using UTM_Market.Core.Entities;

// --- UTM Market | .NET 10 Native AOT Architecture ---

var builder = Host.CreateApplicationBuilder(args);

// 1. Configuration & Environments
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// 2. Register Layers
builder.Services.AddInfrastructure();
builder.Services.AddApplication();

// 3. Register Orchestrator
builder.Services.AddSingleton<IUTMOrchestrator, UTMOrchestrator>();

using var host = builder.Build();

// 4. Execution Logic
var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => 
{
    e.Cancel = true;
    cts.Cancel();
};

var orchestrator = host.Services.GetRequiredService<IUTMOrchestrator>();
await orchestrator.RunMenuAsync(cts.Token);

// --- Orchestrator Implementation ---

public interface IUTMOrchestrator
{
    Task RunMenuAsync(CancellationToken ct);
}

public class UTMOrchestrator(IServiceProvider serviceProvider) : IUTMOrchestrator
{
    public async Task RunMenuAsync(CancellationToken ct)
    {
        bool exit = false;

        while (!exit && !ct.IsCancellationRequested)
        {
            Console.Clear();
            Console.WriteLine("""
                =========================================
                    UTM MARKET - MODERN CLI SYSTEM
                =========================================
                1. List all products
                2. Find product by ID
                3. Register new product
                4. Exit
                =========================================
                """);
            Console.Write("Select an option: ");

            var option = Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        await ListAllProductsAsync(ct);
                        break;
                    case "2":
                        await FindProductByIdAsync(ct);
                        break;
                    case "3":
                        await RegisterProductAsync(ct);
                        break;
                    case "4":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error]: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("Goodbye!");
    }

    private async Task ListAllProductsAsync(CancellationToken ct)
    {
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();

        Console.WriteLine("\n--- PRODUCT CATALOG ---");
        Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,-10} | {4,-5}", "ID", "Name", "SKU", "Price", "Stock");
        Console.WriteLine(new string('-', 60));

        await foreach (var product in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3:C2} | {4,-5}", 
                product.ProductID, product.Name, product.SKU, product.Price, product.Stock);
        }

        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
    }

    private async Task FindProductByIdAsync(CancellationToken ct)
    {
        Console.Write("\nEnter Product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID. Must be an integer.");
        }
        else
        {
            using var scope = serviceProvider.CreateScope();
            var useCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();

            var product = await useCase.ExecuteAsync(id, ct);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
            }
            else
            {
                Console.WriteLine($"""
                    -----------------------------
                    ID:    {product.ProductID}
                    Name:  {product.Name}
                    SKU:   {product.SKU}
                    Brand: {product.Brand ?? "N/A"}
                    Price: {product.Price:C2}
                    Stock: {product.Stock}
                    -----------------------------
                    """);
            }
        }

        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
    }

    private async Task RegisterProductAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- REGISTER NEW PRODUCT ---");

        string name = Prompt("Name: ", s => !string.IsNullOrWhiteSpace(s));
        string sku = Prompt("SKU: ", s => !string.IsNullOrWhiteSpace(s));
        string? brand = PromptOptional("Brand (Optional): ");
        
        decimal price = PromptDecimal("Price: ");
        int stock = PromptInt("Stock: ");

        var product = new Product(0, name, sku) 
        { 
            Brand = brand,
            Price = price,
            Stock = stock
        };

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();

        int newId = await useCase.ExecuteAsync(product, ct);
        Console.WriteLine($"\nSuccess! Product registered with ID: {newId}");

        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
    }

    private static string Prompt(string message, Func<string, bool> validator)
    {
        while (true)
        {
            Console.Write(message);
            var input = Console.ReadLine();
            if (input != null && validator(input)) return input;
            Console.WriteLine("Invalid input. Please try again.");
        }
    }

    private static string? PromptOptional(string message)
    {
        Console.Write(message);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }

    private static decimal PromptDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0) return result;
            Console.WriteLine("Invalid price. Must be a positive decimal.");
        }
    }

    private static int PromptInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int result) && result >= 0) return result;
            Console.WriteLine("Invalid number. Must be a positive integer.");
        }
    }
}
