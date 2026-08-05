using Querying_Data;
using Querying_Data.BulkInsertOperations;
using Querying_Data.Models;
using Querying_Data.NonQueryOperations;
using Querying_Data.QueryingData;
using Z.Dapper.Plus;

class Program
{
    static async Task Main(string[] args)
    {
        DapperPlusManager.Entity<Product>().Table("SalesLT.Product");

        /*var singleValueQueryManager = new SingleValueQueryManager();
        var count = await singleValueQueryManager.GetTotalCustomerAsync();
        var customerId = 22;
        var lastName = await singleValueQueryManager.GetCustomerLastname(customerId);
        Console.WriteLine($"Total Customers: {count}");
        Console.WriteLine($"Last Name of Customer {customerId}: {lastName}");

        var singleRowQueryManager = new SingleRowQueryManager();
        var customer = await singleRowQueryManager.GetCumer(customerId);

        var multipleRowQueryManager = new MultipleRowQueryManager();
        var products = await multipleRowQueryManager.GetProductsByColourAsync("Red");

        Console.WriteLine(customer);*/

        var dataInsertManager = new DataInsertManager();
        var exampleProduct = new Product()
        {
            ProductId = 0,
            Name = "BMX 825 Bike",
            ProductNumber = "BK-M68B-56",
            Color = "White",
            StandardCost = 500.00m,
            ListPrice = 749.99m,
            Size = "M",
            Weight = 15.5m,
            ProductCategoryId = 1,
            ProductModelId = 42,
            SellStartDate = DateTime.UtcNow,
            SellEndDate = DateTime.UtcNow.AddYears(2),
            DiscontinuedDate = null,
            ThumbNailPhoto = null,
            ThumbnailPhotoFileName = "bike-thumb3.jpg",
            rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };

        var exampleProduct2 = new Product()
        {
            ProductId = 0,
            Name = "BMX 369 Bike",
            ProductNumber = "BK-M68B-91",
            Color = "Yellow",
            StandardCost = 500.00m,
            ListPrice = 749.99m,
            Size = "M",
            Weight = 15.5m,
            ProductCategoryId = 1,
            ProductModelId = 42,
            SellStartDate = DateTime.UtcNow,
            SellEndDate = DateTime.UtcNow.AddYears(2),
            DiscontinuedDate = null,
            ThumbNailPhoto = null,
            ThumbnailPhotoFileName = "bike-thumb4.jpg",
            rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };

        var products = new List<Product>
        {
            exampleProduct,
            exampleProduct2
        };

        /*var newProductId = dataInsertManager.InsertProductReturnId(exampleProduct);
        Console.WriteLine($"New Product Id: {newProductId}");*/
        // dataInsertManager.InsertProducts(products);

        // var dataRemovalManager = new DataRemovalManager();
        // dataRemovalManager.DeleteProduct(1004);
        // dataRemovalManager.DeleteProductsFromId(1003);

        /*var dataUpdateManger = new DataUpdateManager();
        dataUpdateManger.SoftDeleteProduct(1002);*/
        
        /*var storedProcedureManager = new StoredProcedureManager();
        var orders = await storedProcedureManager.GetOrdersByCustomerAsync(30027);*/
        
        /*var readerManager = new ReaderManager();
        await readerManager.PrintOrderOverMinAmount(1000);*/

        /*var relationalQueryManager = new RelationalQueryManager();
        *var orders = await relationalQueryManager.GetOrdersWithDetailsAsync(1000);*/

        /*var bulkInsertManager = new BulkInsertManager();
        await bulkInsertManager.BulkInsertProductsAsync(Config.dummyProducts);*/

        /*var bulkUpdateManager = new BulkUpdateManager();
        var productsToUpdate = Config.dummyProducts.Take(2).ToList();
        productsToUpdate[0].ProductId = 1008;
        productsToUpdate[1].ProductId = 1009;
        productsToUpdate[0].Name = "Mountain Bike Arvua";
        productsToUpdate[1].Name = "Road Bike Arvua";
        await bulkUpdateManager.BulkUpdateProductsAsync(productsToUpdate);*/

        var bulkDeleteManager = new BulkDeleteManager();
        var productsToDelete = Config.dummyProducts.Take(2).ToList();
        productsToDelete[0].ProductId = 1008;
        productsToDelete[1].ProductId = 1009;
        await bulkDeleteManager.BulkDeleteProducts(productsToDelete);

    }
}