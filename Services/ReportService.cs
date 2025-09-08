using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;

namespace ShopApi.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SalesSummaryDto> GetSalesSummaryAsync()
    {
        
        var totalSales = await _context.Sales.SumAsync(s => s.TotalAmount);
        var totalProfit = await _context.Sales.SumAsync(s => s.Profit);
        var totalTransactions = await _context.Sales.CountAsync();

        return new SalesSummaryDto
        {
            TotalSales = totalSales,
            TotalProfit = totalProfit,
            TotalTransactions = totalTransactions
        };
    }

    public async Task<IEnumerable<StockReportDto>> GetStockReportAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Select(p => new StockReportDto
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Stock = p.Stock,
                CategoryName = p.Category!.Name
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<SalesByCustomerDto>> GetSalesByCustomerAsync()
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .GroupBy(s => new { s.CustomerId, s.Customer!.Name })
            .Select(g => new SalesByCustomerDto
            {
                CustomerId = g.Key.CustomerId,
                CustomerName = g.Key.Name,
                TotalSpent = g.Sum(s => s.TotalAmount),
                TotalProfit = g.Sum(s => s.Profit)
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<SalesByCategoryDto>> GetSalesByCategoryAsync()
    {
        return await _context.SaleItems
            .Include(si => si.Product)
            .ThenInclude(p => p.Category)
            .GroupBy(si => new { si.Product!.CategoryId, si.Product!.Category!.Name })
            .Select(g => new SalesByCategoryDto
            {
                CategoryId = g.Key.CategoryId,
                CategoryName = g.Key.Name,
                TotalSales = g.Sum(si => si.Quantity * si.Product!.SellingPrice),
                TotalProfit = g.Sum(si => si.Quantity * (si.Product!.SellingPrice - si.Product.CostPrice))
            })
            .ToListAsync();
    }
}
