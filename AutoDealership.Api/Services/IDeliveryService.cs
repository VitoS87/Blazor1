using AutoDealership.Api.GraphQL;

namespace AutoDealership.Api.Services;

public interface IDeliveryService
{
    Task<DeliveryOrderDto> FormOrderAsync();
}