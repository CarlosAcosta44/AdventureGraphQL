public record AddProductInput(
    string Name,
    string ProductNumber,
    decimal ListPrice,
    int? ProductSubcategoryId);

public record AddProductPayload(
    int ProductId,
    string Name,
    decimal ListPrice);