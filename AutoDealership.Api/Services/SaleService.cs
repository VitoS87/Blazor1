using AutoDealership.Api.Data;
using AutoDealership.Api.GraphQL;
using AutoDealership.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoDealership.Api.Services;

public class SaleService : ISaleService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public SaleService(IDbContextFactory<AppDbContext> factory) => _factory = factory;

    private static IQueryable<SaleDto> SelectDto(IQueryable<Sale> q) =>
        q.Select(s => new SaleDto(
            s.Id, s.SaleDate, s.Amount,
            s.Car.Brand + " " + s.Car.Model,
            s.Customer.LastName + " " + s.Customer.FirstName,
            s.Seller.LastName + " " + s.Seller.FirstName));

    private static (DateTime From, DateTime To) LastMonthWindow()
    {
        var to = DateTime.Now;
        return (to.AddMonths(-1), to);
    }

    public async Task<List<SaleDto>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var ordered = db.Sales.AsNoTracking().OrderBy(s => s.SaleDate);
        return await SelectDto(ordered).ToListAsync();
    }

    public async Task<decimal> GetTotalAmountLastMonthAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var (from, to) = LastMonthWindow();

        var amounts = await db.Sales.AsNoTracking()
            .Where(s => s.SaleDate >= from && s.SaleDate <= to)
            .Select(s => s.Amount)
            .ToListAsync();

        return amounts.Sum();
    }

    public async Task<List<SaleDto>> GetCustomerPurchasesAsync(int customerId)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var ordered = db.Sales.AsNoTracking()
            .Where(s => s.CustomerId == customerId)
            .OrderByDescending(s => s.SaleDate);
        return await SelectDto(ordered).ToListAsync();
    }

    public async Task<List<SellerSalesTotalDto>> GetSellersTotalsLastMonthAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var (from, to) = LastMonthWindow();

        // Сначала достаём данные из БД, потом считаем и сортируем в памяти
        var sellers = await db.Sellers.AsNoTracking()
            .Select(s => new { s.Id, Name = s.LastName + " " + s.FirstName })
            .ToListAsync();

        var sales = await db.Sales.AsNoTracking()
            .Where(x => x.SaleDate >= from && x.SaleDate <= to)
            .Select(x => new { x.SellerId, x.Amount })
            .ToListAsync();

        return sellers
            .Select(s => new SellerSalesTotalDto(
                s.Id,
                s.Name,
                sales.Count(x => x.SellerId == s.Id),
                sales.Where(x => x.SellerId == s.Id).Sum(x => x.Amount)))
            .OrderByDescending(x => x.TotalAmount)
            .ToList();
    }
}