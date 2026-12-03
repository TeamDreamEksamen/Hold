// Indeholder de oplysninger, der kræves for at afmelde et medlem fra et hold.

namespace HoldMicroservice.DTOer;

public record AfmeldingRequestDto
(
    Guid HoldId
);