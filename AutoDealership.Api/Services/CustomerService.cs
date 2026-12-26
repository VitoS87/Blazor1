using AutoDealership.Api.Data;
using AutoDealership.Api.GraphQL;
using Microsoft.EntityFrameworkCore;

namespace AutoDealership.Api.Services;

public class CustomerService : ICustomerService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public CustomerService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    public async Task<List<CustomerDto>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Customers.AsNoTracking()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Select(c => new CustomerDto(
                c.Id, c.LastName, c.FirstName, c.MiddleName, c.Phone, c.Email))
            .ToListAsync();
    }
}