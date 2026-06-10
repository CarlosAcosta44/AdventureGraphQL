namespace AdventureGraphQL.Api.GraphQL;

/// <summary>
/// Contrato de entrada con los datos requeridos para crear un producto.
/// </summary>
public record AddProductInput(
    string Name,
    string ProductNumber,
    decimal ListPrice,
    int? ProductSubcategoryId);

/// <summary>
/// Contrato de salida (Payload) que devuelve la API tras una creación exitosa.
/// </summary>
public record AddProductPayload(
    int ProductId,
    string Name,
    decimal ListPrice);