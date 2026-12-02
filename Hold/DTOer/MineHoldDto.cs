// Indeholder oplysninger om den indloggede brugers egne holdtilmeldinger og deres aktuelle status.

using Hold.Modeller;

namespace Hold.DTOer;

public record MineHoldDto
(
    Guid HoldId,
    string HoldNavn,
    DateTime StartTid,
    DateTime SlutTid,
    TilmeldingStatus Status,
    int? VentelistePlacering
);