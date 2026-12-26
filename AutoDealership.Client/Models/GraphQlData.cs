using AutoDealership.Client.Models;

namespace AutoDealership.Client.Models;

// Обёртки ответа GraphQL — по одной на каждый корневой запрос
public class CatalogData { public List<CarDto>? Catalog { get; set; } }
public class CarsInSalonData { public List<CarDto>? CarsInSalon { get; set; } }
public class CarsOnSaleOverYearData { public List<CarDto>? CarsOnSaleOverYear { get; set; } }
public class CarsByClassData { public List<CarDto>? CarsByClassInSalon { get; set; } }
public class CustomersData { public List<CustomerDto>? Customers { get; set; } }
public class CustomerPurchasesData { public List<SaleDto>? CustomerPurchases { get; set; } }
public class SalesData { public List<SaleDto>? Sales { get; set; } }
public class SalesTotalData { public decimal SalesTotalLastMonth { get; set; } }
public class SellersData { public List<SellerSalesTotalDto>? SellerSalesTotalsLastMonth { get; set; } }
public class DeliveryData { public DeliveryOrderDto? DeliveryOrder { get; set; } }