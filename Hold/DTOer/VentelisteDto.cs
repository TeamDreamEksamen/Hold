// Indeholder oplysninger om et medlems placering på ventelisten til et hold.

namespace Hold.DTOer;

public record VentelisteDto
(
    Guid HoldId,
    int Placering,
    int AntalForanDig
);