namespace AutoDealership.Api.Models;

public class Car
{
    public int Id { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Color { get; set; } = string.Empty;
    public string CarClass { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime ArrivalDate { get; set; }
    public bool InStock { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public string FullName => $"{Brand} {Model} ({Year})";
}