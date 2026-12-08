//Repræsenterer et træningshold, som medlemmer kan tilmelde sig.
//Indeholder information om holdtype, træner, tidspunkt, kapacitet og tilhørende tilmeldinger.

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HoldMicroservice.Modeller;

public class Hold
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid HoldId { get; set; }

    public string HoldNavn { get; set; } = string.Empty;

    public HoldType HoldType { get; set; }

    public Guid TraenerId { get; set; }

    public Guid FitnessCenterId { get; set; }

    public DateTime StartTid { get; set; }

    public DateTime SlutTid { get; set; }

    public int Kapacitet { get; set; }
}