using HoldMicroservice.Modeller;

namespace HoldMicroservice.Repositories;

public interface IHoldRepository
{
    // HoldMicroservice
    Task<List<HoldMicroservice>> GetAlleHoldAsync();

    Task<HoldMicroservice?> GetHoldByIdAsync(Guid holdId);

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