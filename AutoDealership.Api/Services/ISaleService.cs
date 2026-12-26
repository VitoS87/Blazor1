using AutoDealership.Api.GraphQL;

namespace AutoDealership.Api.Services;

public interface ISaleService
{
    Task<List<SaleDto>> GetAllAsync();
    Task<decimal> GetTotalAmountLastMonthAsync();
    Task<List<SaleDto>> GetCustomerPurchasesAsync(int customerId);
    Task<List<SellerSalesTotalDto>> GetSellersTotalsLastMonthAsync();
}