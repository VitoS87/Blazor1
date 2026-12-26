using AutoDealership.Api.GraphQL;

namespace AutoDealership.Api.Services;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync();
}