namespace HoldMicroservice.MessageEvents;

public record HoldTilmeldt(
    Guid HoldId, 
    Guid MedlemId,
    string Type = "HoldTilmeldt"
    );