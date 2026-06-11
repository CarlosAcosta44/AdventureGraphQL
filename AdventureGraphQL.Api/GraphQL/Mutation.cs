using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using HotChocolate;
using HotChocolate.Subscriptions;

public class Mutation
{
    public async Task<AddProductPayload> AddProductAsync(
        AddProductInput input,
        AdventureWorksContext context,
        [Service] ITopicEventSender sender,
        CancellationToken ct)
    {
        if (input.ListPrice < 0)
            throw new GraphQLException("El precio no puede ser negativo.");

        var product = new Product
        {
            Name = input.Name,
            ProductNumber = input.ProductNumber,
            ListPrice = input.ListPrice,
            ProductSubcategoryID = input.ProductSubcategoryId,  
            SellStartDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            rowguid = Guid.NewGuid()                            
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        var payload = new AddProductPayload(
            product.ProductID,   // ← corregido
            product.Name,
            product.ListPrice);

        await sender.SendAsync(nameof(Subscription.OnProductAdded), payload, ct);

        return payload;
    }

    [Error(typeof(ProductNotFoundException))]
    public async Task<Product> UpdatePriceAsync(
        int id, decimal newPrice,
        AdventureWorksContext context,
        CancellationToken ct)
    {
        var product = await context.Products.FindAsync([id], ct)
            ?? throw new ProductNotFoundException(id);

        product.ListPrice = newPrice;
        await context.SaveChangesAsync(ct);
        return product;
    }
}

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(int id)
        : base($"No existe el producto con id {id}.") { }
}