using HoldMicroservice.DTOer;
using HoldMicroservice.Modeller;

namespace HoldMicroservice.Service;

public interface IHoldService
{
    Task<IEnumerable<HoldOversigtDto>> GetAlleHoldAsync();

    Task<List<Hold>> GetHoldFiltreretAsync(HoldType? holdType);
    Task<HoldDetaljerDto?> GetHoldByIdAsync(Guid holdId);

    Task<IEnumerable<MineHoldDto>> GetMineHoldAsync(
        Guid medlemId);

    Task<BookingResponseDto> BookHoldAsync(
        Guid medlemId,
        Guid holdId);

    Task AfmeldHoldAsync(
        Guid medlemId,
        Guid holdId);
}