namespace AutoDealership.Client.Models;

public class CarDto
{
    public int Id { get; set; }
    public string Vin { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public string Color { get; set; } = "";
    public string CarClass { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime ArrivalDate { get; set; }
    public bool InStock { get; set; }
}

public class CustomerDto
{
    public int Id { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
}

public class SaleDto
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal Amount { get; set; }
    public string Car { get; set; } = "";
    public string Customer { get; set; } = "";
    public string Seller { get; set; } = "";
}

public class SellerSalesTotalDto
{
    public int SellerId { get; set; }
    public string SellerName { get; set; } = "";
    public int SalesCount { get; set; }
    public decimal TotalAmount { get; set; }
}

public class DeliveryOrderItemDto
{
    public int CarId { get; set; }
    public string Vin { get; set; } = "";
    public string FullName { get; set; } = "";
    public string CarClass { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime ArrivalDate { get; set; }
}

public class DeliveryOrderDto
{
    public DateTime CreatedAt { get; set; }
    public int ItemsCount { get; set; }
    public List<DeliveryOrderItemDto> Items { get; set; } = new();
}