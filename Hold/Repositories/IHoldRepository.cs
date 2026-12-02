using Hold.Modeller;

namespace Hold.Repositories;

public interface IHoldRepository
{
    // Hold
    Task<List<Hold>> GetAlleHoldAsync();

    Task<Hold?> GetHoldByIdAsync(Guid holdId);

    // Tilmeldinger
    Task<List<Tilmelding>> GetTilmeldingerByHoldAsync(
        Guid holdId);

    Task<List<Tilmelding>> GetTilmeldingerByMedlemAsync(
        Guid medlemId);

    Task<Tilmelding?> GetTilmeldingAsync(
        Guid holdId,
        Guid medlemId);

    Task AddTilmeldingAsync(Tilmelding tilmelding);

    Task UpdateTilmeldingAsync(Tilmelding tilmelding);
}