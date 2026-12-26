namespace AutoDealership.Api.Models;

public class Seller
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public string FullName => $"{LastName} {FirstName}";
}