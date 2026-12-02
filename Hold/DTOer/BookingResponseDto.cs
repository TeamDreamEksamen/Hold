// Returnerer resultatet af en bookingforespørgsel, herunder bookingstatus og eventuel ventelisteplacering.

using Hold.Modeller;

namespace Hold.DTOer;

public record BookingResponseDto
(
    Guid HoldId,
    TilmeldingStatus Status,
    int? VentelistePlacering
);