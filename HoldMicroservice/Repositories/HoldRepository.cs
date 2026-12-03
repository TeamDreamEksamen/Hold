using HoldMicroservice.Modeller;
using MongoDB.Driver;

namespace HoldMicroservice.Repositories;

public class HoldRepository : IHoldRepository
{
    private readonly IMongoCollection<HoldMicroservice> _holdCollection;
    private readonly IMongoCollection<Tilmelding> _tilmeldingCollection;

    public HoldRepository(IMongoDatabase database)
    {
        _holdCollection = database.GetCollection<HoldMicroservice>("holds");

        _tilmeldingCollection =
            database.GetCollection<Tilmelding>("tilmeldinger");
    }

    // Henter alle hold
    public async Task<List<HoldMicroservice>> GetAlleHoldAsync()
    {
        return await _holdCollection
            .Find(_ => true)
            .ToListAsync();
    }

    // Henter et bestemt hold
    public async Task<HoldMicroservice?> GetHoldByIdAsync(Guid holdId)
    {
        return await _holdCollection
            .Find(h => h.HoldId == holdId)
            .FirstOrDefaultAsync();
    }

    // Henter alle tilmeldinger til et hold
    public async Task<List<Tilmelding>> GetTilmeldingerByHoldAsync(
        Guid holdId)
    {
        return await _tilmeldingCollection
            .Find(t => t.HoldId == holdId)
            .ToListAsync();
    }

    // Henter alle tilmeldinger for et medlem
    public async Task<List<Tilmelding>> GetTilmeldingerByMedlemAsync(
        Guid medlemId)
    {
        return await _tilmeldingCollection
            .Find(t => t.MedlemId == medlemId)
            .ToListAsync();
    }

    // Finder et medlems tilmelding til et bestemt hold
    public async Task<Tilmelding?> GetTilmeldingAsync(
        Guid holdId,
        Guid medlemId)
    {
        return await _tilmeldingCollection
            .Find(t =>
                t.HoldId == holdId &&
                t.MedlemId == medlemId)
            .FirstOrDefaultAsync();
    }

    // Opretter en tilmelding
    public async Task AddTilmeldingAsync(Tilmelding tilmelding)
    {
        await _tilmeldingCollection.InsertOneAsync(tilmelding);
    }

    // Opdaterer en eksisterende tilmelding
    public async Task UpdateTilmeldingAsync(Tilmelding tilmelding)
    {
        var filter = Builders<Tilmelding>.Filter
            .Eq(t => t.TilmeldingsId, tilmelding.TilmeldingsId);

        await _tilmeldingCollection.ReplaceOneAsync(
            filter,
            tilmelding);
    }
}