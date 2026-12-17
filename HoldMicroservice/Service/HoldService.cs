using HoldMicroservice.DTOer;
using HoldMicroservice.Modeller;
using HoldMicroservice.Repositories;
using HoldMicroservice.MessageProducer;
using HoldMicroservice.MessageEvents;

namespace HoldMicroservice.Service;

public class HoldService : IHoldService
{
    private readonly IHoldRepository _repository;
    private readonly IRabbitMQProducer _producer;

    public HoldService(IHoldRepository repository, IRabbitMQProducer producer)
    {
        _repository = repository;
        _producer = producer;
    }
    
    //henter alle hold
    public async Task<IEnumerable<HoldOversigtDto>> GetAlleHoldAsync()
    {
        var holdListe = await _repository.GetAlleHoldAsync();

        var resultat = new List<HoldOversigtDto>();

        foreach (var hold in holdListe)
        {
            var tilmeldinger =
                await _repository.GetTilmeldingerByHoldAsync(
                    hold.HoldId);

            var antalDeltagere = tilmeldinger.Count(
                t => t.Status == TilmeldingStatus.Tilmeldt);

            resultat.Add(new HoldOversigtDto(
                hold.HoldId,
                hold.HoldNavn,
                hold.HoldType,
                hold.StartTid,
                hold.SlutTid,
                hold.Kapacitet,
                antalDeltagere,
                antalDeltagere >= hold.Kapacitet
            ));
        }

        return resultat;
    }

    public async Task<List<Hold>> GetHoldFiltreretAsync(HoldType? holdType)
    {
        var hold = await _repository.GetAlleHoldAsync();
        if (holdType.HasValue)
        {
            return hold.Where(h => h.HoldType == holdType.Value).ToList();
        }

        return hold;
    }


    // Henter detaljer om et bestemt hold
    public async Task<HoldDetaljerDto?> GetHoldByIdAsync(Guid holdId)
    {
        var hold = await _repository.GetHoldByIdAsync(holdId);

        if (hold == null)
            return null;

        var tilmeldinger =
            await _repository.GetTilmeldingerByHoldAsync(holdId);

        var antalDeltagere = tilmeldinger.Count(
            t => t.Status == TilmeldingStatus.Tilmeldt);

        return new HoldDetaljerDto(
            hold.HoldId,
            hold.HoldNavn,
            hold.HoldType,
            hold.TraenerId,
            hold.FitnessCenterId,
            hold.StartTid,
            hold.SlutTid,
            hold.Kapacitet,
            antalDeltagere
        );
    }
    
    
    //henter alle medlemmets tilmeldte hold
    public async Task<IEnumerable<MineHoldDto>> GetMineHoldAsync(
        Guid medlemId)
    {
        var tilmeldinger =
            await _repository.GetTilmeldingerByMedlemAsync(medlemId);

        var resultat = new List<MineHoldDto>();

        foreach (var tilmelding in tilmeldinger.Where(
                     t => t.Status != TilmeldingStatus.Afmeldt))
        {
            var hold = await _repository.GetHoldByIdAsync(
                tilmelding.HoldId);

            if (hold == null)
                continue;

            resultat.Add(new MineHoldDto(
                hold.HoldId,
                hold.HoldNavn,
                hold.StartTid,
                hold.SlutTid,
                tilmelding.Status,
                tilmelding.VentelistePlacering
            ));
        }

        return resultat;
    }
    
    
    //opretter booking af hold
    public async Task<BookingResponseDto> BookHoldAsync(
        Guid medlemId,
        Guid holdId)
    {
        var hold = await _repository.GetHoldByIdAsync(holdId);

        if (hold == null)
            throw new InvalidOperationException("Holdet findes ikke.");

        if (hold.Kapacitet <= 0)
            throw new InvalidOperationException(
                "Holdet har ingen ledige pladser.");

        var eksisterendeTilmelding =
            await _repository.GetTilmeldingAsync(
                holdId,
                medlemId);

        if (eksisterendeTilmelding != null &&
            eksisterendeTilmelding.Status != TilmeldingStatus.Afmeldt)
        {
            throw new InvalidOperationException(
                "Du er allerede tilmeldt dette hold.");
        }

        var tilmeldinger =
            await _repository.GetTilmeldingerByHoldAsync(holdId);

        var antalDeltagere = tilmeldinger.Count(
            t => t.Status == TilmeldingStatus.Tilmeldt);

        TilmeldingStatus status;
        int? ventelistePlacering = null;

        if (antalDeltagere < hold.Kapacitet)
        {
            status = TilmeldingStatus.Tilmeldt;
        }
        else
        {
            status = TilmeldingStatus.Venteliste;
            
            var venteliste = tilmeldinger
                .Where(t => t.Status == TilmeldingStatus.Venteliste);
            
            ventelistePlacering = venteliste.Any()
                ? venteliste.Max(t => t.VentelistePlacering ?? 0) + 1
                : 1;
        }

        var tilmelding = eksisterendeTilmelding ?? new Tilmelding
        {
            TilmeldingsId = Guid.NewGuid(),
            HoldId = holdId,
            MedlemId = medlemId
            
        };

        tilmelding.Status = status;
        tilmelding.OprettetTidspunkt = DateTime.UtcNow;
        tilmelding.VentelistePlacering = ventelistePlacering;

        if (eksisterendeTilmelding == null)
        {
            await _repository.AddTilmeldingAsync(tilmelding);
        }
        else
        {
            await _repository.UpdateTilmeldingAsync(tilmelding);
        }

        if (status == TilmeldingStatus.Tilmeldt)
        {
            //RabbitMQ producer metode kaldes og besked sendes til medlemskabService
            //Sender tilmeldt besked til medlem
            await _producer.PublishAsync(new HoldTilmeldt(holdId, medlemId), "hold-events", "hold.Tilmeldt"); 
        }
        else if (status == TilmeldingStatus.Venteliste)
        {
            //Sender en besked om status = venteliste
            await _producer.PublishAsync(new SatPaaVenteliste(holdId, medlemId), "hold-events", "hold.SatPaaVenteliste"); 
        }
        else
        {
            //Sender en besked om status = afmeldt
            await _producer.PublishAsync(new Afmeldt(holdId, medlemId), "hold-events", "hold.Afmeldt");
        }

        return new BookingResponseDto(
            holdId,
            status,
            ventelistePlacering
        );
    }
    
    
    //afmelder booking af hold
    public async Task AfmeldHoldAsync(
        Guid medlemId,
        Guid holdId)
    {
        var tilmelding =
            await _repository.GetTilmeldingAsync(
                holdId,
                medlemId);

        if (tilmelding == null ||
            tilmelding.Status == TilmeldingStatus.Afmeldt)
        {
            throw new InvalidOperationException(
                "Du er ikke tilmeldt dette hold.");
        }

        var varBooket =
            tilmelding.Status == TilmeldingStatus.Tilmeldt;

        tilmelding.Status = TilmeldingStatus.Afmeldt;
        tilmelding.VentelistePlacering = null;

        await _repository.UpdateTilmeldingAsync(tilmelding);

        // Hvis medlemmet stod på ventelisten,
        // skal vi blot opdatere placeringerne.
        if (!varBooket)
        {
            await OpdaterVentelisteAsync(holdId);
            return;
        }

        // Find næste medlem på ventelisten
        var tilmeldinger =
            await _repository.GetTilmeldingerByHoldAsync(holdId);

        var naestePaVenteliste = tilmeldinger
            .Where(t => t.Status == TilmeldingStatus.Venteliste)
            .OrderBy(t => t.VentelistePlacering)
            .FirstOrDefault();

        // Giv pladsen til næste medlem
        if (naestePaVenteliste != null)
        {
            naestePaVenteliste.Status = TilmeldingStatus.Tilmeldt;
            naestePaVenteliste.VentelistePlacering = null;

            await _repository.UpdateTilmeldingAsync(
                naestePaVenteliste);
        }

        await OpdaterVentelisteAsync(holdId);
    }
    
    //opdaterer venteliste placeringerne
    private async Task OpdaterVentelisteAsync(Guid holdId)
    {
        var tilmeldinger =
            await _repository.GetTilmeldingerByHoldAsync(holdId);

        var venteliste = tilmeldinger
            .Where(t => t.Status == TilmeldingStatus.Venteliste)
            .OrderBy(t => t.VentelistePlacering)
            .ToList();

        for (int i = 0; i < venteliste.Count; i++)
        {
            venteliste[i].VentelistePlacering = i + 1;

            await _repository.UpdateTilmeldingAsync(
                venteliste[i]);
        }
    }
    
}
