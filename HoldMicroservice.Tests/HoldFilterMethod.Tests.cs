using HoldMicroservice.MessageProducer;
using HoldMicroservice.Modeller;
using HoldMicroservice.Repositories;
using HoldMicroservice.Service;
using Moq;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace HoldMicroservice.Test;


[TestClass]
public class HoldFilterMethod_Tests
{
    private Mock<IHoldRepository> _mockRepository = null;
    private IHoldService _mockService = null;
    private Mock<IRabbitMQProducer> _mockRabbitMQProducer = null;

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IHoldRepository>();
        _mockRabbitMQProducer = new Mock<IRabbitMQProducer>();
        _mockService = new HoldService(_mockRepository.Object,  _mockRabbitMQProducer.Object);
    }

    
    //Testser filter metode uden filtrering
    [TestMethod]
    public async Task GetHoldFilteredAsync_NonFiltered()
    {
        //AAA Tilgang
        
        //Arrange
        var hold = new List<Hold>()
        {
            new() { HoldNavn = "YogaHold", Kapacitet = 24, HoldType = HoldType.Yoga },
            new() { HoldNavn = "Pilates", Kapacitet = 20, HoldType = HoldType.Pilates }
        };
        _mockRepository.Setup(r => r.GetAlleHoldAsync()).ReturnsAsync(hold);
        
        //Act
        var result = await _mockService.GetHoldFiltreretAsync(null);
        
        //Assert
        Assert.AreEqual(2, result.Count);
    }


    [TestMethod]
    public async Task GetHoldFilteredasync_WithFilter()
    {
        
        //Arrange
        var hold = new List<Hold>()
        {
            new() { HoldNavn = "YogaHold", Kapacitet = 24, HoldType = HoldType.Yoga },
            new() { HoldNavn = "Pilates", Kapacitet = 20, HoldType = HoldType.Pilates }
        };
        _mockRepository.Setup(r => r.GetAlleHoldAsync()).ReturnsAsync(hold);
        
        //Act
        var result = await _mockService.GetHoldFiltreretAsync(HoldType.Yoga);
        
        //Assert
        Assert.AreEqual(1, result.Count);
    }
    
}