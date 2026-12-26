using AutoDealership.Api.Data;
using AutoDealership.Api.GraphQL;
using Microsoft.EntityFrameworkCore;

namespace AutoDealership.Api.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public DeliveryService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    public async Task<DeliveryOrderDto> FormOrderAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        var items = await db.Cars.AsNoTracking()
            .Where(c => !c.InStock)
            .OrderBy(c => c.Brand)
            .ThenBy(c => c.Model)
            .Select(c => new DeliveryOrderItemDto(
                c.Id, c.Vin,
                c.Brand + " " + c.Model + " (" + c.Year + ")",
                c.CarClass, c.Price, c.ArrivalDate))
            .ToListAsync();

        return new DeliveryOrderDto(DateTime.Now, items.Count, items);
    }
}