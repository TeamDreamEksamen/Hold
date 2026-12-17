using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HoldMicroservice.DTOer;
using HoldMicroservice.Service;

namespace HoldMicroservice.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class HoldController : ControllerBase
{
    private readonly IHoldService _holdService;
    private readonly ILogger<HoldController> _logger;

    public HoldController(IHoldService holdService,  ILogger<HoldController> logger)
    {
        _holdService = holdService;
        _logger = logger;
        
        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddr = ips.First().MapToIPv4().ToString();
        _logger.LogInformation(1, $"HoldMicroService svarer fra: {ipAddr}");
    }
    
    //henter en oversigt over alle tilgængelige hold.
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HoldOversigtDto>>> GetAlleHold()
    {
        var hold = await _holdService.GetAlleHoldAsync();
        _logger.LogInformation($"Henter alle hold fra HoldService");
        return Ok(hold);
    }
    
    //henter detaljer for et specifikt hold.
    [AllowAnonymous]
    [HttpGet("{holdId:guid}")]
    public async Task<ActionResult<HoldDetaljerDto>> GetHold(Guid holdId)
    {
        var hold = await _holdService.GetHoldByIdAsync(holdId);

        if (hold == null)
        {
            _logger.LogWarning($"Hold med Id: {holdId} blev ikke fundet");
            return NotFound();
        }
            
        _logger.LogInformation($"Henter hold med Id: {holdId}");
        return Ok(hold);
    }
    
    //henter den indloggede brugers bookinger.
    [Authorize]
    [HttpGet("mine-hold")]
    public async Task<ActionResult<IEnumerable<MineHoldDto>>> GetMineHold()
    {
        var medlemIdClaim = User.FindFirst("MedlemId")?.Value;

        if (!Guid.TryParse(medlemIdClaim, out var medlemId))
        {
            return Forbid();
        }

        var mineHold =
            await _holdService.GetMineHoldAsync(medlemId);
        
        _logger.LogInformation($"Henter alle hold udfra medlemsId: {medlemId}");
        return Ok(mineHold);
    }
    
    //booker den indloggede bruger på et hold.
    [Authorize]
    [HttpPost("book")]
    public async Task<ActionResult<BookingResponseDto>> BookHold(
        BookingRequestDto request)
    {
        var medlemIdClaim = User.FindFirst("MedlemId")?.Value;

        if (!Guid.TryParse(medlemIdClaim, out var medlemId))
        {
            return Forbid();
        }
        
        var resultat =
            await _holdService.BookHoldAsync(
                medlemId,
                request.HoldId);
        
        _logger.LogInformation($"Booker medlem med Id: {medlemId} til hold med Id: {resultat.HoldId}");
        return Ok(resultat);
    }
    
    //afmelder den indloggede bruger fra et hold.
    [Authorize]
    [HttpDelete("{holdId:guid}/afmeld")]
    public async Task<IActionResult> AfmeldHold(Guid holdId)
    {
        var medlemIdClaim = User.FindFirst("MedlemId")?.Value;

        if (!Guid.TryParse(medlemIdClaim, out var medlemId))
        {
            return Forbid();
        }

        await _holdService.AfmeldHoldAsync(
            medlemId,
            holdId);
        
        _logger.LogInformation($"Afmelder medlem med Id: {medlemId} fra hold med Id: {holdId}");
        return NoContent();
    }
}