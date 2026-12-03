// Indeholder detaljerede oplysninger om et specifikt hold, herunder tidspunkt, træner og kapacitet.

using HoldMicroservice.Modeller;

namespace HoldMicroservice.DTOer;

public record HoldDetaljerDto
(
    Guid HoldId,
    string HoldNavn,
    HoldType HoldType,
    Guid TraenerId,
    Guid FitnessCenterId,
    DateTime StartTid,
    DateTime SlutTid,
    int Kapacitet,
    int AktuelleDeltagere
);