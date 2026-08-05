using Dapper;
using Microsoft.Data.SqlClient;
using Querying_Data.Models;

namespace Querying_Data.NonQueryOperations;

public class DataInsertManager
{
    public void InsertProduct(Product product)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = @"INSERT INTO SalesLT.Product(
                            Name, 
                            ProductNumber, 
                            Color,
                            StandardCost,
                            ListPrice,
                            Size,
                            Weight,
                            ProductCategoryID,
                            ProductModelID,
                            SellStartDate,
                            SellEndDate,
                            DiscontinuedDate,
                            ThumbnailPhoto,
                            ThumbnailPhotoFileName,
                            rowguid,
                            ModifiedDate
                        )
                        VALUES(
                            @Name, 
                            @ProductNumber, 
                            @Color,
                            @StandardCost,
                            @ListPrice,
                            @Size,
                            @Weight,
                            @ProductCategoryID,
                            @ProductModelID,
                            @SellStartDate,
                            @SellEndDate,
                            @DiscontinuedDate,
                            @ThumbnailPhoto,
                            @ThumbnailPhotoFileName,
                            @rowguid,
                            @ModifiedDate
                         );";

        connection.Execute(sql, product);
    }

    public int InsertProductReturnId(Product product)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = @"INSERT INTO SalesLT.Product(
                            Name, 
                            ProductNumber, 
                            Color,
                            StandardCost,
                            ListPrice,
                            Size,
                            Weight,
                            ProductCategoryID,
                            ProductModelID,
                            SellStartDate,
                            SellEndDate,
                            DiscontinuedDate,
                            ThumbnailPhoto,
                            ThumbnailPhotoFileName,
                            rowguid,
                            ModifiedDate
                        )
                        VALUES(
                            @Name, 
                            @ProductNumber, 
                            @Color,
                            @StandardCost,
                            @ListPrice,
                            @Size,
                            @Weight,
                            @ProductCategoryID,
                            @ProductModelID,
                            @SellStartDate,
                            @SellEndDate,
                            @DiscontinuedDate,
                            @ThumbnailPhoto,
                            @ThumbnailPhotoFileName,
                            @rowguid,
                            @ModifiedDate
                         );
                        Select Cast(Scope_Identity() as INT);";

        var productId = connection.ExecuteScalar<int>(sql, product);
        return productId;
    }

    public void InsertProducts(List<Product> products)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = @"INSERT INTO SalesLT.Product(
                            Name, 
                            ProductNumber, 
                            Color,
                            StandardCost,
                            ListPrice,
                            Size,
                            Weight,
                            ProductCategoryID,
                            ProductModelID,
                            SellStartDate,
                            SellEndDate,
                            DiscontinuedDate,
                            ThumbnailPhoto,
                            ThumbnailPhotoFileName,
                            rowguid,
                            ModifiedDate
                        )
                        VALUES(
                            @Name, 
                            @ProductNumber, 
                            @Color,
                            @StandardCost,
                            @ListPrice,
                            @Size,
                            @Weight,
                            @ProductCategoryID,
                            @ProductModelID,
                            @SellStartDate,
                            @SellEndDate,
                            @DiscontinuedDate,
                            @ThumbnailPhoto,
                            @ThumbnailPhotoFileName,
                            @rowguid,
                            @ModifiedDate
                         );";

        connection.Execute(sql, products);
    }
}