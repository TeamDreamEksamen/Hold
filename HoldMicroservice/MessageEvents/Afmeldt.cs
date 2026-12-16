namespace HoldMicroservice.MessageEvents;

public record Afmeldt(
    
    Guid HoldId, 
    Guid MedlemId, 
    string Type = "Afmeldt"
    
    );