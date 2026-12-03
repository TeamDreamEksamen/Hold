// Returnerer resultatet af en bookingforespørgsel, herunder bookingstatus og eventuel ventelisteplacering.

using HoldMicroservice.Modeller;

namespace HoldMicroservice.DTOer;

public record BookingResponseDto
(
    Guid HoldId,
    TilmeldingStatus Status,
    int? VentelistePlacering
);