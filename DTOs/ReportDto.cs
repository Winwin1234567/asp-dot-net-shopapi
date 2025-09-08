namespace ShopApi.DTOs;

public class SalesSummaryDto
{
    public decimal TotalSales { get; set; }
    public decimal TotalProfit { get; set; }
    public int TotalTransactions { get; set; }
}

public class StockReportDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Stock { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

public class SalesByCustomerDto
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public decimal TotalProfit { get; set; }
}

public class SalesByCategoryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalSales { get; set; }
    public decimal TotalProfit { get; set; }
}
