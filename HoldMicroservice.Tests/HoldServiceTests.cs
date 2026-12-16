using HoldMicroservice.MessageProducer;
using HoldMicroservice.Modeller;
using HoldMicroservice.Repositories;
using HoldMicroservice.Service;
using Moq;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace HoldMicroservice.Test;

// Unit tests af HoldService. Repository mockes med Moq,
// så vi kun tester forretningslogikken i service-laget.
[TestClass]
public class HoldServiceTests
{
    private Mock<IHoldRepository> _repositoryMock = null!;
    private HoldService _service = null!;
    private Mock<IRabbitMQProducer> _producerMock = null;

    [TestInitialize]
    public void Setup()
    {
        _repositoryMock = new Mock<IHoldRepository>();
        _producerMock = new Mock<IRabbitMQProducer>();
        _service = new HoldService(_repositoryMock.Object, _producerMock.Object);
        
    }

    // Test 1: Når der er ledige pladser, skal medlemmet blive tilmeldt
    // og en ny tilmelding skal gemmes via repository.
    [TestMethod]
    public async Task BookHoldAsync_LedigePladser_TilmelderMedlemOgGemmerTilmelding()
    {
        // Arrange
        var medlemId = Guid.NewGuid();
        var holdId = Guid.NewGuid();
        var hold = new Hold { HoldId = holdId, Kapacitet = 2 };

        _repositoryMock.Setup(r => r.GetHoldByIdAsync(holdId))
            .ReturnsAsync(hold);
        _repositoryMock.Setup(r => r.GetTilmeldingAsync(holdId, medlemId))
            .ReturnsAsync((Tilmelding?)null);
        _repositoryMock.Setup(r => r.GetTilmeldingerByHoldAsync(holdId))
            .ReturnsAsync(new List<Tilmelding>
            {
                new() { HoldId = holdId, MedlemId = Guid.NewGuid(), Status = TilmeldingStatus.Tilmeldt }
            });

        // Act
        var resultat = await _service.BookHoldAsync(medlemId, holdId);

        // Assert
        Assert.AreEqual(holdId, resultat.HoldId);
        Assert.AreEqual(TilmeldingStatus.Tilmeldt, resultat.Status);
        Assert.IsNull(resultat.VentelistePlacering);

        _repositoryMock.Verify(r => r.AddTilmeldingAsync(It.Is<Tilmelding>(t =>
            t.HoldId == holdId &&
            t.MedlemId == medlemId &&
            t.Status == TilmeldingStatus.Tilmeldt &&
            t.VentelistePlacering == null)), Times.Once);
        _repositoryMock.Verify(r => r.UpdateTilmeldingAsync(It.IsAny<Tilmelding>()), Times.Never);
    }

    // Test 2: Når holdet er fuldt booket, skal medlemmet på venteliste
    // og placeres bagerst (højeste nuværende placering + 1).
    [TestMethod]
    public async Task BookHoldAsync_HoldetErFuldt_SaetterMedlemPaaVentelisteBagerst()
    {
        // Arrange
        var medlemId = Guid.NewGuid();
        var holdId = Guid.NewGuid();
        var hold = new Hold { HoldId = holdId, Kapacitet = 1 };

        _repositoryMock.Setup(r => r.GetHoldByIdAsync(holdId))
            .ReturnsAsync(hold);
        _repositoryMock.Setup(r => r.GetTilmeldingAsync(holdId, medlemId))
            .ReturnsAsync((Tilmelding?)null);
        _repositoryMock.Setup(r => r.GetTilmeldingerByHoldAsync(holdId))
            .ReturnsAsync(new List<Tilmelding>
            {
                new() { HoldId = holdId, MedlemId = Guid.NewGuid(), Status = TilmeldingStatus.Tilmeldt },
                new() { HoldId = holdId, MedlemId = Guid.NewGuid(), Status = TilmeldingStatus.Venteliste, VentelistePlacering = 1 },
                new() { HoldId = holdId, MedlemId = Guid.NewGuid(), Status = TilmeldingStatus.Venteliste, VentelistePlacering = 2 }
            });

        // Act
        var resultat = await _service.BookHoldAsync(medlemId, holdId);

        // Assert
        Assert.AreEqual(TilmeldingStatus.Venteliste, resultat.Status);
        Assert.AreEqual(3, resultat.VentelistePlacering);

        _repositoryMock.Verify(r => r.AddTilmeldingAsync(It.Is<Tilmelding>(t =>
            t.MedlemId == medlemId &&
            t.Status == TilmeldingStatus.Venteliste &&
            t.VentelistePlacering == 3)), Times.Once);
    }

    // Test 3: Når et tilmeldt medlem afmelder sig, skal pladsen gives videre
    // til nummer 1 på ventelisten, og resten af ventelisten skal rykke op.
    [TestMethod]
    public async Task AfmeldHoldAsync_TilmeldtMedlemAfmelder_ForsteFraVentelistenFaarPladsen()
    {
        // Arrange
        var medlemId = Guid.NewGuid();
        var holdId = Guid.NewGuid();

        var afmelder = new Tilmelding
        {
            HoldId = holdId, MedlemId = medlemId, Status = TilmeldingStatus.Tilmeldt
        };
        var nummerEt = new Tilmelding
        {
            HoldId = holdId, MedlemId = Guid.NewGuid(), Status = TilmeldingStatus.Venteliste, VentelistePlacering = 1
        };
        var nummerTo = new Tilmelding
        {
            HoldId = holdId, MedlemId = Guid.NewGuid(), Status = TilmeldingStatus.Venteliste, VentelistePlacering = 2
        };

        _repositoryMock.Setup(r => r.GetTilmeldingAsync(holdId, medlemId))
            .ReturnsAsync(afmelder);
        _repositoryMock.Setup(r => r.GetTilmeldingerByHoldAsync(holdId))
            .ReturnsAsync(new List<Tilmelding> { afmelder, nummerEt, nummerTo });

        // Act
        await _service.AfmeldHoldAsync(medlemId, holdId);

        // Assert
        Assert.AreEqual(TilmeldingStatus.Afmeldt, afmelder.Status);
        Assert.IsNull(afmelder.VentelistePlacering);

        Assert.AreEqual(TilmeldingStatus.Tilmeldt, nummerEt.Status);
        Assert.IsNull(nummerEt.VentelistePlacering);

        Assert.AreEqual(TilmeldingStatus.Venteliste, nummerTo.Status);
        Assert.AreEqual(1, nummerTo.VentelistePlacering);

        _repositoryMock.Verify(r => r.UpdateTilmeldingAsync(afmelder), Times.Once);
        _repositoryMock.Verify(r => r.UpdateTilmeldingAsync(nummerEt), Times.Once);
        _repositoryMock.Verify(r => r.UpdateTilmeldingAsync(nummerTo), Times.Once);
    }
}
