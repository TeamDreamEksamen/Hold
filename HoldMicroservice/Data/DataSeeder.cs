using HoldMicroservice.Modeller;
using MongoDB.Driver;

namespace HoldMicroservice.Data;

public class DataSeeder
{
    private readonly IMongoCollection<Hold> _holdCollection;
    private readonly IMongoCollection<Tilmelding> _tilmeldingCollection;

    public DataSeeder(IMongoDatabase database)
    {
        _holdCollection = database.GetCollection<Hold>("holds");

        _tilmeldingCollection =
            database.GetCollection<Tilmelding>("tilmeldinger");
    }

    public async Task SeedAsync()
    {
        var holdExists = await _holdCollection.Find(_ => true).AnyAsync();

        if (!holdExists)
        {
            var yogaMorgenId = Guid.NewGuid();
            var yogaAftenId = Guid.NewGuid();
            var pilatesBasisId = Guid.NewGuid();
            var pilatesAdvancedId = Guid.NewGuid();
            var hiitExpressId = Guid.NewGuid();
            var hiitChallengeId = Guid.NewGuid();
            var zumbaPartyId = Guid.NewGuid();
            var zumbaLatinId = Guid.NewGuid();
            var coreStabilityId = Guid.NewGuid();
            var benBlastId = Guid.NewGuid();
            var overkropPowerId = Guid.NewGuid();

            var holdListe = new List<Hold>
            {
                new()
                {
                    HoldId = yogaMorgenId,
                    HoldNavn = "Morgen Yoga",
                    HoldType = HoldType.Yoga,
                    TraenerId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FitnessCenterId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    StartTid = DateTime.UtcNow.AddDays(1).AddHours(8),
                    SlutTid = DateTime.UtcNow.AddDays(1).AddHours(9),
                    Kapacitet = 15
                },

                new()
                {
                    HoldId = yogaAftenId,
                    HoldNavn = "Aften Yoga",
                    HoldType = HoldType.Yoga,
                    TraenerId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FitnessCenterId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    StartTid = DateTime.UtcNow.AddDays(2).AddHours(18),
                    SlutTid = DateTime.UtcNow.AddDays(2).AddHours(19),
                    Kapacitet = 15
                },

                new()
                {
                    HoldId = pilatesBasisId,
                    HoldNavn = "Pilates Basis",
                    HoldType = HoldType.Pilates,
                    TraenerId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FitnessCenterId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    StartTid = DateTime.UtcNow.AddDays(1).AddHours(17),
                    SlutTid = DateTime.UtcNow.AddDays(1).AddHours(18),
                    Kapacitet = 12
                },

                new()
                {
                    HoldId = pilatesAdvancedId,
                    HoldNavn = "Pilates Advanced",
                    HoldType = HoldType.Pilates,
                    TraenerId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FitnessCenterId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    StartTid = DateTime.UtcNow.AddDays(3).AddHours(17),
                    SlutTid = DateTime.UtcNow.AddDays(3).AddHours(18),
                    Kapacitet = 12
                },

                new()
                {
                    HoldId = hiitExpressId,
                    HoldNavn = "HIIT Express",
                    HoldType = HoldType.HIIT,
                    TraenerId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    FitnessCenterId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    StartTid = DateTime.UtcNow.AddDays(1).AddHours(19),
                    SlutTid = DateTime.UtcNow.AddDays(1).AddHours(20),
                    Kapacitet = 10
                },

                new()
                {
                    HoldId = hiitChallengeId,
                    HoldNavn = "HIIT Challenge",
                    HoldType = HoldType.HIIT,
                    TraenerId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    FitnessCenterId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    StartTid = DateTime.UtcNow.AddDays(4).AddHours(18),
                    SlutTid = DateTime.UtcNow.AddDays(4).AddHours(19),
                    Kapacitet = 20
                },

                new()
                {
                    HoldId = zumbaPartyId,
                    HoldNavn = "Zumba Party",
                    HoldType = HoldType.Zumba,
                    TraenerId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    FitnessCenterId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                    StartTid = DateTime.UtcNow.AddDays(2).AddHours(18),
                    SlutTid = DateTime.UtcNow.AddDays(2).AddHours(19),
                    Kapacitet = 25
                },

                new()
                {
                    HoldId = zumbaLatinId,
                    HoldNavn = "Latin Zumba",
                    HoldType = HoldType.Zumba,
                    TraenerId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    FitnessCenterId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                    StartTid = DateTime.UtcNow.AddDays(4).AddHours(18),
                    SlutTid = DateTime.UtcNow.AddDays(4).AddHours(19),
                    Kapacitet = 25
                },

                new()
                {
                    HoldId = coreStabilityId,
                    HoldNavn = "Core Stability",
                    HoldType = HoldType.Core,
                    TraenerId = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    FitnessCenterId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                    StartTid = DateTime.UtcNow.AddDays(1).AddHours(16),
                    SlutTid = DateTime.UtcNow.AddDays(1).AddHours(17),
                    Kapacitet = 15
                },

                new()
                {
                    HoldId = benBlastId,
                    HoldNavn = "Ben Blast",
                    HoldType = HoldType.StyrketræningBen,
                    TraenerId = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    FitnessCenterId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                    StartTid = DateTime.UtcNow.AddDays(2).AddHours(17),
                    SlutTid = DateTime.UtcNow.AddDays(2).AddHours(18),
                    Kapacitet = 10
                },

                new()
                {
                    HoldId = overkropPowerId,
                    HoldNavn = "Overkrop Power",
                    HoldType = HoldType.StyrketræningOverkrop,
                    TraenerId = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    FitnessCenterId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                    StartTid = DateTime.UtcNow.AddDays(3).AddHours(18),
                    SlutTid = DateTime.UtcNow.AddDays(3).AddHours(19),
                    Kapacitet = 10
                }
            };

            await _holdCollection.InsertManyAsync(holdListe);

            var medlemmer = Enumerable.Range(1, 25)
                .Select(i =>
                    Guid.Parse($"10000000-0000-0000-0000-{i:D12}"))
                .ToList();

            var tilmeldinger = new List<Tilmelding>();

            // Morgen Yoga (8 tilmeldte)
            for (int i = 0; i < 8; i++)
            {
                tilmeldinger.Add(new Tilmelding
                {
                    TilmeldingsId = Guid.NewGuid(),
                    HoldId = yogaMorgenId,
                    MedlemId = medlemmer[i],
                    OprettetTidspunkt = DateTime.UtcNow.AddDays(-7),
                    Status = TilmeldingStatus.Tilmeldt
                });
            }

            // Aften Yoga (fuldt)
            for (int i = 0; i < 15; i++)
            {
                tilmeldinger.Add(new Tilmelding
                {
                    TilmeldingsId = Guid.NewGuid(),
                    HoldId = yogaAftenId,
                    MedlemId = medlemmer[i],
                    OprettetTidspunkt = DateTime.UtcNow.AddDays(-6),
                    Status = TilmeldingStatus.Tilmeldt
                });
            }

            // HIIT Express (fuldt + venteliste)
            for (int i = 0; i < 10; i++)
            {
                tilmeldinger.Add(new Tilmelding
                {
                    TilmeldingsId = Guid.NewGuid(),
                    HoldId = hiitExpressId,
                    MedlemId = medlemmer[i],
                    OprettetTidspunkt = DateTime.UtcNow.AddDays(-5),
                    Status = TilmeldingStatus.Tilmeldt
                });
            }

            tilmeldinger.Add(new Tilmelding
            {
                TilmeldingsId = Guid.NewGuid(),
                HoldId = hiitExpressId,
                MedlemId = medlemmer[10],
                OprettetTidspunkt = DateTime.UtcNow.AddDays(-2),
                Status = TilmeldingStatus.Venteliste,
                VentelistePlacering = 1
            });

            tilmeldinger.Add(new Tilmelding
            {
                TilmeldingsId = Guid.NewGuid(),
                HoldId = hiitExpressId,
                MedlemId = medlemmer[11],
                OprettetTidspunkt = DateTime.UtcNow.AddDays(-2),
                Status = TilmeldingStatus.Venteliste,
                VentelistePlacering = 2
            });

            tilmeldinger.Add(new Tilmelding
            {
                TilmeldingsId = Guid.NewGuid(),
                HoldId = hiitExpressId,
                MedlemId = medlemmer[12],
                OprettetTidspunkt = DateTime.UtcNow.AddDays(-2),
                Status = TilmeldingStatus.Venteliste,
                VentelistePlacering = 3
            });

            // Ben Blast (fuldt + venteliste)
            for (int i = 13; i < 23; i++)
            {
                tilmeldinger.Add(new Tilmelding
                {
                    TilmeldingsId = Guid.NewGuid(),
                    HoldId = benBlastId,
                    MedlemId = medlemmer[i],
                    OprettetTidspunkt = DateTime.UtcNow.AddDays(-4),
                    Status = TilmeldingStatus.Tilmeldt
                });
            }

            tilmeldinger.Add(new Tilmelding
            {
                TilmeldingsId = Guid.NewGuid(),
                HoldId = benBlastId,
                MedlemId = medlemmer[23],
                OprettetTidspunkt = DateTime.UtcNow.AddDays(-1),
                Status = TilmeldingStatus.Venteliste,
                VentelistePlacering = 1
            });

            tilmeldinger.Add(new Tilmelding
            {
                TilmeldingsId = Guid.NewGuid(),
                HoldId = benBlastId,
                MedlemId = medlemmer[24],
                OprettetTidspunkt = DateTime.UtcNow.AddDays(-1),
                Status = TilmeldingStatus.Venteliste,
                VentelistePlacering = 2
            });

            // Afmeldt medlem
            tilmeldinger.Add(new Tilmelding
            {
                TilmeldingsId = Guid.NewGuid(),
                HoldId = pilatesBasisId,
                MedlemId = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                OprettetTidspunkt = DateTime.UtcNow.AddDays(-10),
                Status = TilmeldingStatus.Afmeldt
            });

            await _tilmeldingCollection.InsertManyAsync(tilmeldinger);
        }
    }
}