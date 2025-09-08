using ShopApi.DTOs;

namespace ShopApi.Services;

public interface ISaleService
{
    Task<SaleDto> CreateSaleAsync(CreateSaleDto dto);
}
