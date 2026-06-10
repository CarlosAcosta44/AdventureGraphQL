using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;

namespace AdventureGraphQL.Api.GraphQL;

public class Mutation
{
    /// <summary>
    /// Crea un nuevo producto en AdventureWorks aplicando reglas de negocio.
    /// </summary>
    public async Task<AddProductPayload> AddProductAsync(
        AddProductInput input,
        [Service] IDbContextFactory<AdventureWorksContext> factory)
    {
        // 1. Validación manual como pide la guía
        if (input.ListPrice < 0)
        {
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage("El precio de lista no puede ser negativo.")
                    .SetCode("INVALID_PRICE")
                    .Build());
        }

        // 2. Crear una instancia fresca del contexto usando la fábrica
        using var context = await factory.CreateDbContextAsync();

        // 3. Mapear el 'Input' (DTO) a la entidad real de la base de datos 'Product'
        var newProduct = new Product
        {
            Name = input.Name,
            ProductNumber = input.ProductNumber,
            ListPrice = input.ListPrice,
            ProductSubcategoryId = input.ProductSubcategoryId,

            // Campos requeridos por la base de datos AdventureWorks que no vienen en el input
            SellStartDate = DateTime.UtcNow,
            Rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.UtcNow
        };

        // 4. Guardar en SQL Server
        context.Products.Add(newProduct);
        await context.SaveChangesAsync();

        // 5. Retornar el 'Payload' con los datos confirmados y el ID autogenerado
        return new AddProductPayload(
            newProduct.ProductId,
            newProduct.Name,
            newProduct.ListPrice
        );
    }
}