// Repræsenterer en medlems tilmelding til et hold.
//Anvendes til både bookinger, ventelistepladser og afmeldinger gennem tilmeldingens status.

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HoldMicroservice.Modeller;

public class Tilmelding
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid TilmeldingsId { get; set; }

    public Guid HoldId { get; set; }

    public Guid MedlemId { get; set; }

    public DateTime OprettetTidspunkt { get; set; }

    public TilmeldingStatus Status { get; set; }

    public int? VentelistePlacering { get; set; }
}