namespace AutoDealership.Api.GraphQL;

public record CarDto(
    int Id, string Vin, string Brand, string Model, int Year,
    string Color, string CarClass, decimal Price,
    DateTime ArrivalDate, bool InStock);

public record CustomerDto(
    int Id, string LastName, string FirstName, string MiddleName,
    string Phone, string Email);

public record SaleDto(
    int Id, DateTime SaleDate, decimal Amount,
    string Car, string Customer, string Seller);

public record SellerSalesTotalDto(
    int SellerId, string SellerName, int SalesCount, decimal TotalAmount);

public record DeliveryOrderItemDto(
    int CarId, string Vin, string FullName, string CarClass,
    decimal Price, DateTime ArrivalDate);

public record DeliveryOrderDto(
    DateTime CreatedAt, int ItemsCount, List<DeliveryOrderItemDto> Items);