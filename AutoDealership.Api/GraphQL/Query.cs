using AutoDealership.Api.Services;
using HotChocolate;

namespace AutoDealership.Api.GraphQL;

public class Query
{
    private readonly ICarCatalogService _catalog;
    private readonly ICustomerService _customers;
    private readonly ISaleService _sales;
    private readonly IDeliveryService _delivery;

    public Query(ICarCatalogService catalog, ICustomerService customers,
                 ISaleService sales, IDeliveryService delivery)
    {
        _catalog = catalog;
        _customers = customers;
        _sales = sales;
        _delivery = delivery;
    }

    [GraphQLDescription("Полный каталог автомобилей")]
    public Task<List<CarDto>> Catalog() => _catalog.GetCatalogAsync();

    [GraphQLDescription("Автомобили, имеющиеся в салоне")]
    public Task<List<CarDto>> CarsInSalon() => _catalog.GetInSalonAsync();

    [GraphQLDescription("Автомобили, находящиеся в продаже более года")]
    public Task<List<CarDto>> CarsOnSaleOverYear() => _catalog.GetOnSaleOverYearAsync();

    [GraphQLDescription("Автомобили заданного класса, имеющиеся в наличии")]
    public Task<List<CarDto>> CarsByClassInSalon(string carClass)
        => _catalog.GetByClassInSalonAsync(carClass);

    [GraphQLDescription("Список всех покупателей")]
    public Task<List<CustomerDto>> Customers() => _customers.GetAllAsync();

    [GraphQLDescription("Список всех продаж: покупатель, продавец, автомобиль, стоимость")]
    public Task<List<SaleDto>> Sales() => _sales.GetAllAsync();

    [GraphQLDescription("Суммарная стоимость продаж за последний месяц")]
    public Task<decimal> SalesTotalLastMonth() => _sales.GetTotalAmountLastMonthAsync();

    [GraphQLDescription("Все покупки заданного покупателя")]
    public Task<List<SaleDto>> CustomerPurchases(int customerId)
        => _sales.GetCustomerPurchasesAsync(customerId);

    [GraphQLDescription("Стоимость продаж каждого продавца за последний месяц")]
    public Task<List<SellerSalesTotalDto>> SellerSalesTotalsLastMonth()
        => _sales.GetSellersTotalsLastMonthAsync();

    [GraphQLDescription("Заказ на доставку: автомобили каталога, отсутствующие в салоне")]
    public Task<DeliveryOrderDto> DeliveryOrder() => _delivery.FormOrderAsync();
}