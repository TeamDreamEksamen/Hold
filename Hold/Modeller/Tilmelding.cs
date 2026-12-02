// Repræsenterer en medlems tilmelding til et hold.
//Anvendes til både bookinger, ventelistepladser og afmeldinger gennem tilmeldingens status.

namespace Hold.Modeller;

public class Tilmelding
{
    public Guid TilmeldingsId { get; set; }

    public Guid HoldId { get; set; }

    public Guid MedlemId { get; set; }

    public DateTime OprettetTidspunkt { get; set; }

    public TilmeldingStatus Status { get; set; }

    public int? VentelistePlacering { get; set; }

    public Hold Hold { get; set; } = null!;
}