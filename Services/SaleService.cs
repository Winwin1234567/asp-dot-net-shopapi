using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;

namespace ShopApi.Services;

public class SaleService : ISaleService
{
    private readonly AppDbContext _context;
    public SaleService(AppDbContext context) => _context = context;

    public async Task<SaleDto> CreateSaleAsync(CreateSaleDto dto)
    {
        decimal total = 0;
        decimal profit = 0;

        var sale = new Sale { CustomerId = dto.CustomerId };

        foreach (var item in dto.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId)
                ?? throw new Exception("Product not found");

            if (product.Stock < item.Quantity)
                throw new Exception("Not enough stock");

            product.Stock -= item.Quantity;

            var saleItem = new SaleItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.SellingPrice,
                Profit = (product.SellingPrice - product.CostPrice) * item.Quantity
            };

            sale.Items.Add(saleItem);
            total += saleItem.UnitPrice * saleItem.Quantity;
            profit += saleItem.Profit;
        }

        sale.TotalAmount = total;
        sale.Profit = profit;

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        var customer = await _context.Customers.FindAsync(sale.CustomerId);

        return new SaleDto
        {
            Id = sale.Id,
            CustomerName = customer?.Name ?? "Unknown",
            Date = sale.Date,
            TotalAmount = sale.TotalAmount,
            Profit = sale.Profit
        };
    }
}
