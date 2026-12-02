// Indeholder de oplysninger, der kræves for at oprette en booking på et hold.

namespace Hold.DTOer;

public record BookingRequestDto
(
    Guid HoldId
);