// Indeholder de oplysninger, der vises i den generelle holdoversigt for medlemmer.

using HoldMicroservice.Modeller;

namespace HoldMicroservice.DTOer;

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