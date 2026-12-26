using AutoDealership.Api.Data;
using AutoDealership.Api.GraphQL;
using AutoDealership.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoDealership.Api.Services;

public class CarCatalogService : ICarCatalogService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public CarCatalogService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    // Проекция применяется ПОСЛЕ Where/OrderBy — только так транслируется в SQL
    private static IQueryable<CarDto> SelectDto(IQueryable<Car> q) =>
        q.Select(c => new CarDto(
            c.Id, c.Vin, c.Brand, c.Model, c.Year,
            c.Color, c.CarClass, c.Price, c.ArrivalDate, c.InStock));

    public async Task<List<CarDto>> GetCatalogAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var ordered = db.Cars.AsNoTracking()
            .OrderBy(c => c.Brand)
            .ThenBy(c => c.Model);
        return await SelectDto(ordered).ToListAsync();
    }

    public async Task<List<CarDto>> GetInSalonAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var ordered = db.Cars.AsNoTracking()
            .Where(c => c.InStock)
            .OrderBy(c => c.Brand)
            .ThenBy(c => c.Model);
        return await SelectDto(ordered).ToListAsync();
    }

    public async Task<List<CarDto>> GetOnSaleOverYearAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var threshold = DateTime.Now.AddYears(-1);
        var ordered = db.Cars.AsNoTracking()
            .Where(c => c.InStock && c.ArrivalDate <= threshold)
            .OrderBy(c => c.ArrivalDate);
        return await SelectDto(ordered).ToListAsync();
    }

    public async Task<List<CarDto>> GetByClassInSalonAsync(string carClass)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var ordered = db.Cars.AsNoTracking()
            .Where(c => c.InStock && c.CarClass.ToLower() == carClass.ToLower())
            .OrderBy(c => c.Brand);
        return await SelectDto(ordered).ToListAsync();
    }
}