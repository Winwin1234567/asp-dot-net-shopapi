namespace ShopApi.DTOs;

public class CreateSaleItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateSaleDto
{
    public int CustomerId { get; set; }
    public List<CreateSaleItemDto> Items { get; set; } = new();
}

public class SaleDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Profit { get; set; }
}
