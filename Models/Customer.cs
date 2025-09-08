namespace ShopApi.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "Default Customer";
    public string? Email { get; set; }
    public bool IsDefault { get; set; } = false;
}
