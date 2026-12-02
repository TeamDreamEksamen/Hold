// Indeholder de oplysninger, der vises i den generelle holdoversigt for medlemmer.

using Hold.Modeller;

namespace Hold.DTOer;

public record HoldOversigtDto
(
    Guid HoldId,
    string HoldNavn,
    HoldType HoldType,
    DateTime StartTid,
    DateTime SlutTid,
    int Kapacitet,
    int AktuelleDeltagere,
    bool ErFuldtBooket
);