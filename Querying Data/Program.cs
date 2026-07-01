using Querying_Data.QueryingData;

class Program
{
    static async Task Main(string[] args)
    {
        var singleValueQueryManager = new SingleValueQueryManager();
        var count = await singleValueQueryManager.GetTotalCustomerAsync();
        var customerId = 22;
        var lastName = await singleValueQueryManager.GetCustomerLastname(customerId);
        Console.WriteLine($"Total Customers: {count}");
        Console.WriteLine($"Last Name of Customer {customerId}: {lastName}");

        var singleRowQueryManager = new SingleRowQueryManager();
        var customer = await singleRowQueryManager.GetCumer(customerId);

        var multipleRowQueryManager = new MultipleRowQueryManager();
        var products = await multipleRowQueryManager.GetProductsByColourAsync("Red");

        Console.WriteLine(customer);
    }
}