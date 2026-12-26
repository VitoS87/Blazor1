using AutoDealership.Api.GraphQL;

namespace AutoDealership.Api.Services;

public interface ICarCatalogService
{
    Task<List<CarDto>> GetCatalogAsync();
    Task<List<CarDto>> GetInSalonAsync();
    Task<List<CarDto>> GetOnSaleOverYearAsync();
    Task<List<CarDto>> GetByClassInSalonAsync(string carClass);
}