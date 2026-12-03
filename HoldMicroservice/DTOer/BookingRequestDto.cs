// Indeholder de oplysninger, der kræves for at oprette en booking på et hold.

namespace HoldMicroservice.DTOer;

public record BookingRequestDto
(
    Guid HoldId
);