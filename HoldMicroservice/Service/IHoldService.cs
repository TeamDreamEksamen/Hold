using HoldMicroservice.DTOer;

namespace HoldMicroservice.Service;

public interface IHoldService
{
    Task<IEnumerable<HoldOversigtDto>> GetAlleHoldAsync();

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