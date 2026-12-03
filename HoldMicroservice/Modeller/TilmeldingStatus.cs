// Angiver den aktuelle status for en tilmelding, eksempelvis booket, venteliste eller afmeldt.

namespace HoldMicroservice.Modeller;

public enum TilmeldingStatus
{
    Tilmeldt = 1,
    Venteliste = 2,
    Afmeldt = 3
}