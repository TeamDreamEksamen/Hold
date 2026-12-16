namespace HoldMicroservice.MessageEvents;

public record SatPaaVenteliste(
    
    Guid HoldId, 
    Guid MedlemId,
    string Type = "SatPaaVenteliste"
    );