using ShopApi.DTOs;

namespace ShopApi.Services;

public interface IReportService
{
    Task<SalesSummaryDto> GetSalesSummaryAsync();
    Task<IEnumerable<StockReportDto>> GetStockReportAsync();
    Task<IEnumerable<SalesByCustomerDto>> GetSalesByCustomerAsync();
    Task<IEnumerable<SalesByCategoryDto>> GetSalesByCategoryAsync();
}
