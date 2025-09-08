
using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    // GET: api/reports/sales-summary
    [HttpGet("sales-summary")]
    public async Task<ActionResult<SalesSummaryDto>> GetSalesSummary()
    {
        var summary = await _service.GetSalesSummaryAsync();
        return Ok(summary);
    }

    // GET: api/reports/stock
    [HttpGet("stock")]
    public async Task<ActionResult<IEnumerable<StockReportDto>>> GetStockReport()
    {
        var report = await _service.GetStockReportAsync();
        return Ok(report);
    }

    // GET: api/reports/sales-by-customer
    [HttpGet("sales-by-customer")]
    public async Task<ActionResult<IEnumerable<SalesByCustomerDto>>> GetSalesByCustomer()
    {
        var report = await _service.GetSalesByCustomerAsync();
        return Ok(report);
    }

    // GET: api/reports/sales-by-category
    [HttpGet("sales-by-category")]
    public async Task<ActionResult<IEnumerable<SalesByCategoryDto>>> GetSalesByCategory()
    {
        var report = await _service.GetSalesByCategoryAsync();
        return Ok(report);
    }
}
