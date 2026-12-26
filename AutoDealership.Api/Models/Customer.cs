namespace AutoDealership.Api.Models;

public class Customer
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public ICollection<Sale> Purchases { get; set; } = new List<Sale>();

    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}